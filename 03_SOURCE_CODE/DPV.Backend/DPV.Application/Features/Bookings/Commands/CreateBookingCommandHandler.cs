using System.Security.Cryptography;
using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.DTOs;
using DPV.Domain.Enums;

namespace DPV.Application.Features.Bookings.Commands;

public sealed record CreateBookingCommand(string DepartureId);

public sealed class CreateBookingCommandHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IDepartureRepository _departureRepository;
    private readonly ITourRepository _tourRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreateBookingCommandHandler(
        ICurrentUserService currentUserService,
        IDepartureRepository departureRepository,
        ITourRepository tourRepository,
        IBookingRepository bookingRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService;
        _departureRepository = departureRepository;
        _tourRepository = tourRepository;
        _bookingRepository = bookingRepository;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<BookingDto> HandleAsync(
        CreateBookingCommand command,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Vui lòng đăng nhập để tạo booking.");
        }

        var departureId = command.DepartureId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(departureId))
        {
            throw new ValidationAppException(new Dictionary<string, string[]>
            {
                ["departureId"] = ["Mã đợt khởi hành không được để trống."]
            });
        }

        var departure = await _departureRepository.GetByIdAsync(departureId, cancellationToken);
        if (departure is null)
        {
            throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành.");
        }

        if (departure.Status != DepartureStatus.OPEN)
        {
            throw new BadRequestAppException(
                "DEPARTURE_NOT_OPEN",
                "Đợt khởi hành hiện không mở để đặt chỗ.");
        }

        var tour = await _tourRepository.GetPublishedByIdAsync(departure.TourId, cancellationToken);
        if (tour is null || !tour.IsPublished())
        {
            throw new BadRequestAppException(
                "TOUR_NOT_PUBLISHED",
                "Tour của đợt khởi hành này hiện không mở công khai.");
        }

        var utcNow = _dateTimeProvider.UtcNow;
        var code = GenerateBookingCode(utcNow);

        // shortcut: no booked-seat counter or idempotency key in 15_MONGODB_DEMO schema, upgrade when DB adds capacity reservation
        var created = await _bookingRepository.CreateAsync(
            code: code,
            customerId: _currentUserService.AccountId,
            departureId: departure.Id,
            createdAtUtc: utcNow,
            cancellationToken: cancellationToken);

        return new BookingDto(
            Id: created.Id,
            Code: created.Code,
            CustomerId: created.CustomerId,
            DepartureId: created.DepartureId,
            Status: created.Status.ToString(),
            CreatedAtUtc: created.CreatedAtUtc);
    }

    private static string GenerateBookingCode(DateTime utcNow)
    {
        var suffix = Convert.ToHexString(RandomNumberGenerator.GetBytes(3));
        return $"BK-{utcNow:yyyyMMdd}-{suffix}";
    }
}
