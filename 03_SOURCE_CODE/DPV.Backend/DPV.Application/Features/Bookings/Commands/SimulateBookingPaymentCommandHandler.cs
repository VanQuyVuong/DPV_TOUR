using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.DTOs;
using DPV.Domain.Entities;
using DPV.Domain.Enums;

namespace DPV.Application.Features.Bookings.Commands;

public sealed record SimulateBookingPaymentCommand(
    string BookingId,
    string PaymentMethod,
    string Outcome,
    string IdempotencyKey);

public sealed class SimulateBookingPaymentCommandHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public SimulateBookingPaymentCommandHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        IBookingRepository bookingRepository,
        IPaymentRepository paymentRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _bookingRepository = bookingRepository;
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<PaymentTransactionDto> HandleAsync(
        SimulateBookingPaymentCommand command,
        CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        if (string.IsNullOrWhiteSpace(command.IdempotencyKey))
        {
            throw new BadRequestAppException("MISSING_IDEMPOTENCY_KEY", "Thiếu idempotencyKey để chống thanh toán trùng.");
        }

        var outcome = command.Outcome?.Trim().ToUpperInvariant();
        if (outcome is not (PaymentStatus.ThanhCong or PaymentStatus.ThatBai))
        {
            throw new BadRequestAppException("INVALID_OUTCOME", "Kết quả thanh toán mô phỏng chỉ nhận THANH_CONG hoặc THAT_BAI.");
        }

        var method = string.IsNullOrWhiteSpace(command.PaymentMethod)
            ? "CHUYEN_KHOAN_QR_MO_PHONG"
            : command.PaymentMethod.Trim().ToUpperInvariant();

        var customer = await _customerRepository.GetByAccountIdAsync(accountId, cancellationToken)
            ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

        var idempotencyKey = command.IdempotencyKey.Trim();

        var result = await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var booking = await _bookingRepository.GetByIdAsync(command.BookingId.Trim(), ct)
                ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

            if (!string.Equals(booking.CustomerId, customer.Id, StringComparison.Ordinal))
            {
                throw new ForbiddenAppException("BOOKING_FORBIDDEN", "Bạn không có quyền thanh toán đơn đặt tour này.");
            }

            var existingPayment = await _paymentRepository.GetByIdempotencyKeyAsync(idempotencyKey, ct);
            if (existingPayment is not null)
            {
                if (!string.Equals(existingPayment.BookingId, booking.Id, StringComparison.Ordinal))
                {
                    throw new ConflictAppException("IDEMPOTENCY_CONFLICT", "Mã idempotencyKey đã được sử dụng cho đơn khác.");
                }
                return existingPayment;
            }

            if (booking.Status != BookingStatus.ChoThanhToan)
            {
                throw new ConflictAppException("BOOKING_ALREADY_PROCESSED", "Đơn đặt tour không ở trạng thái chờ thanh toán.");
            }

            var now = _clock.UtcNow;
            var txCode = $"TX-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var payment = await _paymentRepository.CreateAsync(new PaymentTransaction
            {
                BookingId = booking.Id,
                TransactionCode = txCode,
                Amount = booking.TotalAmount,
                PaymentMethod = method,
                PaymentType = "TOAN_BO",
                Status = outcome,
                PaidAtUtc = outcome == PaymentStatus.ThanhCong ? now : null,
                Note = outcome == PaymentStatus.ThanhCong
                    ? "Thanh toán mô phỏng thành công (3A)."
                    : "Thanh toán mô phỏng thất bại (3A).",
                ProviderReference = $"SIM-{txCode}",
                IdempotencyKey = idempotencyKey
            }, ct);

            var nextBookingStatus = outcome == PaymentStatus.ThanhCong
                ? BookingStatus.DaThanhToan
                : BookingStatus.ChoThanhToan;

            var updated = await _bookingRepository.TryUpdatePaymentOutcomeAsync(
                booking.Id,
                BookingStatus.ChoThanhToan,
                nextBookingStatus,
                outcome,
                ct);

            if (!updated)
            {
                throw new ConflictAppException("BOOKING_STATUS_CONFLICT", "Trạng thái đơn đặt tour đã thay đổi, vui lòng thử lại.");
            }

            return payment;
        }, cancellationToken);

        return new PaymentTransactionDto(
            result.Id,
            result.BookingId,
            result.TransactionCode,
            result.Amount,
            result.PaymentMethod,
            result.PaymentType,
            result.Status,
            result.PaidAtUtc,
            result.Note,
            result.IdempotencyKey);
    }
}
