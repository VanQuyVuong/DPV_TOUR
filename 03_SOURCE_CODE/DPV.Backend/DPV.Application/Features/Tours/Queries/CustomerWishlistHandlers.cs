using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Features.Tours.Queries;

public sealed record WishlistItemDto(
    string Id,
    string TourId,
    DateTime CreatedAtUtc,
    PublicTourDto? Tour);

public sealed class GetMyWishlistQueryHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly ICustomerWishlistRepository _wishlistRepository;
    private readonly ITourRepository _tourRepository;

    public GetMyWishlistQueryHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        ICustomerWishlistRepository wishlistRepository,
        ITourRepository tourRepository)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _wishlistRepository = wishlistRepository;
        _tourRepository = tourRepository;
    }

    public async Task<IReadOnlyList<WishlistItemDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var customer = await _customerRepository.GetByAccountIdAsync(accountId, cancellationToken);
        if (customer is null)
        {
            return [];
        }

        var items = await _wishlistRepository.GetByCustomerIdAsync(customer.Id, cancellationToken);
        if (items.Count == 0)
        {
            return [];
        }

        var tours = await _tourRepository.GetPublicToursByIdsAsync(
            items.Select(i => i.TourId).ToArray(),
            cancellationToken);
        var tourMap = tours.ToDictionary(t => t.Id, GetPublicToursQueryHandler.Map);

        return items
            .Select(i => new WishlistItemDto(
                i.Id,
                i.TourId,
                i.CreatedAtUtc,
                tourMap.GetValueOrDefault(i.TourId)))
            .ToArray();
    }
}

public sealed class AddToWishlistCommandHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly ITourRepository _tourRepository;
    private readonly ICustomerWishlistRepository _wishlistRepository;
    private readonly IDateTimeProvider _clock;

    public AddToWishlistCommandHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        ITourRepository tourRepository,
        ICustomerWishlistRepository wishlistRepository,
        IDateTimeProvider clock)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _tourRepository = tourRepository;
        _wishlistRepository = wishlistRepository;
        _clock = clock;
    }

    public async Task<WishlistItemDto> HandleAsync(string tourId, CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var tour = await _tourRepository.GetPublicTourByIdAsync(tourId.Trim(), cancellationToken)
            ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour công khai.");

        var customer = await _customerRepository.EnsureByAccountIdAsync(
            accountId,
            "Khách hàng DPV",
            cancellationToken);

        var item = await _wishlistRepository.AddIdempotentAsync(
            customer.Id,
            tour.Id,
            _clock.UtcNow,
            cancellationToken);

        return new WishlistItemDto(item.Id, item.TourId, item.CreatedAtUtc, GetPublicToursQueryHandler.Map(tour));
    }
}

public sealed class RemoveFromWishlistCommandHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly ICustomerWishlistRepository _wishlistRepository;

    public RemoveFromWishlistCommandHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        ICustomerWishlistRepository wishlistRepository)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _wishlistRepository = wishlistRepository;
    }

    public async Task HandleAsync(string tourId, CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var customer = await _customerRepository.GetByAccountIdAsync(accountId, cancellationToken);
        if (customer is null)
        {
            return;
        }

        await _wishlistRepository.RemoveAsync(customer.Id, tourId.Trim(), cancellationToken);
    }
}
