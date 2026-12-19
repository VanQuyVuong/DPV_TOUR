using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Domain.Common;

namespace DPV.Application.Features.Bookings.Commands;

public sealed record BookingCancellationPreviewDto(
    string BookingId,
    string BookingCode,
    string CurrentStatus,
    string PaymentStatus,
    DateTime DepartureStartUtc,
    bool CanCancel,
    double HoursBeforeDeparture,
    int FeePercent,
    int RefundPercent,
    decimal TotalAmount,
    decimal FeeAmount,
    decimal RefundAmount,
    string TierLabel,
    string? ReasonIfBlocked);

public sealed record CancelMyBookingResultDto(
    string BookingId,
    string BookingCode,
    string NewStatus,
    string PaymentStatus,
    int FeePercent,
    int RefundPercent,
    decimal FeeAmount,
    decimal RefundAmount,
    DateTime CancelledAtUtc,
    string Reason,
    string TierLabel);

public sealed record GetBookingCancellationPreviewQuery(string BookingId);
public sealed record CancelMyBookingCommand(string BookingId, string Reason);

public sealed class GetBookingCancellationPreviewQueryHandler(
    ICurrentUserService currentUser,
    ICustomerProfileRepository customerRepository,
    IBookingRepository bookingRepository,
    IBookingCancellationRepository cancellationRepository)
{
    private static readonly HashSet<string> CancellableStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "CHO_THANH_TOAN",
        "DA_THANH_TOAN",
        "DA_XAC_NHAN"
    };

    public async Task<BookingCancellationPreviewDto> HandleAsync(
        GetBookingCancellationPreviewQuery query,
        CancellationToken cancellationToken = default)
    {
        var accountId = currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var customer = await customerRepository.GetByAccountIdAsync(accountId, cancellationToken)
            ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

        var booking = await bookingRepository.GetByIdAsync(query.BookingId.Trim(), cancellationToken)
            ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

        if (!string.Equals(booking.CustomerId, customer.Id, StringComparison.Ordinal))
        {
            throw new ForbiddenAppException("BOOKING_FORBIDDEN", "Bạn không có quyền truy cập đơn đặt tour này.");
        }

        var departureStartUtc = await cancellationRepository.GetDepartureStartDateUtcAsync(booking.DepartureId, cancellationToken)
            ?? throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành của đơn đặt tour.");

        var isPaid = string.Equals(booking.PaymentStatus, "DA_THANH_TOAN", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(booking.Status, "DA_THANH_TOAN", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(booking.Status, "DA_XAC_NHAN", StringComparison.OrdinalIgnoreCase);

        if (!CancellableStatuses.Contains(booking.Status))
        {
            return new BookingCancellationPreviewDto(
                booking.Id,
                booking.Code,
                booking.Status,
                booking.PaymentStatus,
                departureStartUtc,
                CanCancel: false,
                HoursBeforeDeparture: Math.Round((departureStartUtc - DateTime.UtcNow).TotalHours, 2),
                FeePercent: 0,
                RefundPercent: 0,
                TotalAmount: booking.TotalAmount,
                FeeAmount: 0m,
                RefundAmount: 0m,
                TierLabel: $"Trạng thái hiện tại ({booking.Status}) không thể hủy",
                ReasonIfBlocked: $"Đơn đặt tour đang ở trạng thái {booking.Status}, không thể thực hiện hủy.");
        }

        var eval = BookingCancellationPolicy.Evaluate(departureStartUtc, DateTime.UtcNow, booking.TotalAmount, isPaid);

        return new BookingCancellationPreviewDto(
            booking.Id,
            booking.Code,
            booking.Status,
            booking.PaymentStatus,
            departureStartUtc,
            eval.CanCancel,
            eval.HoursBeforeDeparture,
            eval.FeePercent,
            eval.RefundPercent,
            booking.TotalAmount,
            eval.FeeAmount,
            eval.RefundAmount,
            eval.TierLabel,
            eval.ReasonIfBlocked);
    }
}

public sealed class CancelMyBookingCommandHandler(
    ICurrentUserService currentUser,
    ICustomerProfileRepository customerRepository,
    IBookingRepository bookingRepository,
    IBookingCancellationRepository cancellationRepository,
    ITransactionUnitOfWork unitOfWork)
{
    private static readonly HashSet<string> CancellableStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "CHO_THANH_TOAN",
        "DA_THANH_TOAN",
        "DA_XAC_NHAN"
    };

    public async Task<CancelMyBookingResultDto> HandleAsync(
        CancelMyBookingCommand command,
        CancellationToken cancellationToken = default)
    {
        var accountId = currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var reason = (command.Reason ?? string.Empty).Trim();
        if (reason.Length < 3 || reason.Length > 500)
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["reason"] = ["Vui lòng nhập lý do hủy tour (từ 3 đến 500 ký tự)."]
            });
        }

        var customer = await customerRepository.GetByAccountIdAsync(accountId, cancellationToken)
            ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

        var booking = await bookingRepository.GetByIdAsync(command.BookingId.Trim(), cancellationToken)
            ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

        if (!string.Equals(booking.CustomerId, customer.Id, StringComparison.Ordinal))
        {
            throw new ForbiddenAppException("BOOKING_FORBIDDEN", "Bạn không có quyền hủy đơn đặt tour này.");
        }

        if (!CancellableStatuses.Contains(booking.Status))
        {
            throw new ConflictAppException(
                "BOOKING_NOT_CANCELLABLE",
                $"Đơn đặt tour đang ở trạng thái {booking.Status}, không thể hủy.");
        }

        var departureStartUtc = await cancellationRepository.GetDepartureStartDateUtcAsync(booking.DepartureId, cancellationToken)
            ?? throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành của đơn đặt tour.");

        var nowUtc = DateTime.UtcNow;
        var isPaid = string.Equals(booking.PaymentStatus, "DA_THANH_TOAN", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(booking.Status, "DA_THANH_TOAN", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(booking.Status, "DA_XAC_NHAN", StringComparison.OrdinalIgnoreCase);

        var eval = BookingCancellationPolicy.Evaluate(departureStartUtc, nowUtc, booking.TotalAmount, isPaid);
        if (!eval.CanCancel)
        {
            throw new ConflictAppException(
                "CANCELLATION_WINDOW_CLOSED",
                eval.ReasonIfBlocked ?? "Không thể hủy tour trong vòng 36 giờ trước giờ khởi hành.");
        }

        var seatsToRestore = booking.CapacitySeats > 0 ? booking.CapacitySeats : booking.TotalGuests;

        await unitOfWork.ExecuteInTransactionAsync<bool>(async ct =>
        {
            await cancellationRepository.ExecuteCancellationAsync(
                new BookingCancellationExecuteInput(
                    booking.Id,
                    booking.Code,
                    booking.DepartureId,
                    accountId,
                    seatsToRestore,
                    isPaid,
                    eval.FeePercent,
                    eval.RefundPercent,
                    eval.FeeAmount,
                    eval.RefundAmount,
                    reason,
                    nowUtc),
                ct);
            return true;
        }, cancellationToken);

        return new CancelMyBookingResultDto(
            booking.Id,
            booking.Code,
            "DA_HUY",
            isPaid ? "CHO_HOAN_TIEN" : booking.PaymentStatus,
            eval.FeePercent,
            eval.RefundPercent,
            eval.FeeAmount,
            eval.RefundAmount,
            nowUtc,
            reason,
            eval.TierLabel);
    }
}
