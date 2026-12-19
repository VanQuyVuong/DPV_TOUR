using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.DTOs;
using DPV.Domain.Entities;
using DPV.Domain.Enums;

namespace DPV.Application.Features.Bookings.Commands;

public sealed record CreateBookingPassengerInput(
    string FullName,
    string PassengerType,
    DateTime? DateOfBirthUtc,
    string? Gender,
    string? Nationality,
    string? DocumentNumber,
    bool IsContactPerson,
    string? Phone,
    string? Email,
    string? Note);

public sealed record CreateBookingCommand(
    string DepartureId,
    string? Note,
    IReadOnlyList<CreateBookingPassengerInput> Passengers);

public sealed class CreateBookingCommandHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly IDepartureRepository _departureRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public CreateBookingCommandHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        IDepartureRepository departureRepository,
        ITourRepository tourRepository,
        IBookingRepository bookingRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _departureRepository = departureRepository;
        _tourRepository = tourRepository;
        _bookingRepository = bookingRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<BookingDto> HandleAsync(
        CreateBookingCommand command,
        CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        if (string.IsNullOrWhiteSpace(command.DepartureId))
        {
            throw new BadRequestAppException("INVALID_DEPARTURE", "Mã đợt khởi hành không được để trống.");
        }

        if (command.Passengers is null || command.Passengers.Count == 0)
        {
            throw new BadRequestAppException("EMPTY_PASSENGERS", "Cần ít nhất 1 hành khách để đặt tour.");
        }

        foreach (var p in command.Passengers)
        {
            if (string.IsNullOrWhiteSpace(p.FullName))
            {
                throw new BadRequestAppException("INVALID_PASSENGER_NAME", "Họ tên hành khách không được để trống.");
            }
            if (!PassengerType.IsValid(p.PassengerType))
            {
                throw new BadRequestAppException("INVALID_PASSENGER_TYPE", $"Loại hành khách không hợp lệ: {p.PassengerType}.");
            }
        }

        var hasContact = command.Passengers.Any(p => p.IsContactPerson);
        var normalizedPassengers = command.Passengers.Select((p, idx) => new BookingPassenger
        {
            FullName = p.FullName.Trim(),
            PassengerType = p.PassengerType,
            DateOfBirthUtc = p.DateOfBirthUtc,
            Gender = p.Gender,
            Nationality = p.Nationality,
            DocumentNumber = p.DocumentNumber,
            IsContactPerson = hasContact ? p.IsContactPerson : idx == 0,
            Phone = p.Phone,
            Email = p.Email,
            Note = p.Note
        }).ToArray();

        var adultCount = normalizedPassengers.Count(p => p.PassengerType == PassengerType.NguoiLon);
        var childCount = normalizedPassengers.Count(p => p.PassengerType == PassengerType.TreEm);
        var infantCount = normalizedPassengers.Count(p => p.PassengerType == PassengerType.EmBe);
        var totalGuests = normalizedPassengers.Length;

        var departure = await _departureRepository.GetByIdAsync(command.DepartureId.Trim(), cancellationToken)
            ?? throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành.");

        if (departure.Status != DepartureStatus.MoDangKy)
        {
            throw new ConflictAppException("DEPARTURE_NOT_OPEN", "Đợt khởi hành hiện không mở đăng ký.");
        }

        var tour = await _tourRepository.GetPublicTourByIdAsync(departure.TourId, cancellationToken)
            ?? throw new NotFoundAppException("TOUR_NOT_PUBLIC", "Tour không tồn tại hoặc chưa ở trạng thái công khai.");

        var adultPrice = departure.AdultPrice > 0 ? departure.AdultPrice : tour.AdultPrice;
        var childPrice = departure.ChildPrice ?? tour.ChildPrice ?? adultPrice;
        var infantPrice = departure.InfantPrice ?? tour.InfantPrice ?? 0m;
        var totalAmount = (adultCount * adultPrice) + (childCount * childPrice) + (infantCount * infantPrice);

        var now = _clock.UtcNow;
        var bookingCode = $"BK-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var created = await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var customer = await _customerRepository.EnsureByAccountIdAsync(
                accountId,
                normalizedPassengers.First(p => p.IsContactPerson).FullName,
                ct);

            var reserved = await _departureRepository.TryReserveSeatsAsync(departure.Id, totalGuests, ct);
            if (!reserved)
            {
                throw new ConflictAppException("INSUFFICIENT_SEATS", "Đợt khởi hành không đủ chỗ trống.");
            }

            var booking = new Booking
            {
                Code = bookingCode,
                CustomerId = customer.Id,
                DepartureId = departure.Id,
                BookedAtUtc = now,
                HoldExpiresAtUtc = now.AddMinutes(15),
                AdultCount = adultCount,
                ChildCount = childCount,
                InfantCount = infantCount,
                TotalGuests = totalGuests,
                AdultUnitPrice = adultPrice,
                ChildUnitPrice = childPrice,
                InfantUnitPrice = infantPrice,
                TotalAmount = totalAmount,
                Status = BookingStatus.ChoThanhToan,
                PaymentStatus = PaymentStatus.ChoThanhToan,
                Note = string.IsNullOrWhiteSpace(command.Note) ? null : command.Note.Trim(),
                Currency = "VND",
                CapacitySeats = totalGuests,
                PriceSnapshotAtUtc = now
            };

            return await _bookingRepository.CreateWithPassengersAsync(booking, normalizedPassengers, ct);
        }, cancellationToken);

        return Map(created);
    }

    internal static BookingDto Map(Booking b) => new(
        b.Id,
        b.Code,
        b.CustomerId,
        b.DepartureId,
        b.BookedAtUtc,
        b.HoldExpiresAtUtc,
        b.AdultCount,
        b.ChildCount,
        b.InfantCount,
        b.TotalGuests,
        b.AdultUnitPrice,
        b.ChildUnitPrice,
        b.InfantUnitPrice,
        b.TotalAmount,
        b.Status,
        b.PaymentStatus,
        b.Note,
        b.Currency,
        b.Passengers.Select(p => new BookingPassengerDto(
            p.Id, p.FullName, p.DateOfBirthUtc, p.Gender, p.PassengerType,
            p.DocumentNumber, p.Nationality, p.Phone, p.Email, p.IsContactPerson, p.Note)).ToArray(),
        b.Payments.Select(p => new PaymentTransactionDto(
            p.Id, p.BookingId, p.TransactionCode, p.Amount, p.PaymentMethod,
            p.PaymentType, p.Status, p.PaidAtUtc, p.Note, p.IdempotencyKey)).ToArray());
}
