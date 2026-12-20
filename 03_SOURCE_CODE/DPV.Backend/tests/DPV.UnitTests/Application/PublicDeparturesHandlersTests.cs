using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Queries;

namespace DPV.UnitTests.Application;

public sealed class PublicDeparturesHandlersTests
{
    [Fact]
    public async Task GetPublicDepartures_ClampsPageAndPageSize()
    {
        var fake = new StubPublicDepartureReadRepository();
        var handler = new GetPublicDeparturesQueryHandler(fake);

        await handler.HandleAsync(new GetPublicDeparturesQuery(Search: "Hoi An", Page: -5, PageSize: 200));

        Assert.NotNull(fake.LastFilter);
        Assert.Equal(1, fake.LastFilter.Page);
        Assert.Equal(50, fake.LastFilter.PageSize);
        Assert.Equal("Hoi An", fake.LastFilter.Search);
    }

    [Fact]
    public async Task GetPublicDepartureDetail_ThrowsNotFound_WhenMissingOrBlank()
    {
        var fake = new StubPublicDepartureReadRepository();
        var handler = new GetPublicDepartureDetailQueryHandler(fake);

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetPublicDepartureDetailQuery("   ")));

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetPublicDepartureDetailQuery("67a000000000000000000001")));
    }

    private sealed class StubPublicDepartureReadRepository : IPublicDepartureReadRepository
    {
        public PublicDepartureFilter? LastFilter { get; private set; }

        public Task<PagedResult<PublicDepartureCardDto>> GetPublicOpenDeparturesAsync(
            PublicDepartureFilter filter,
            CancellationToken cancellationToken = default)
        {
            LastFilter = filter;
            return Task.FromResult(new PagedResult<PublicDepartureCardDto>([], 0, filter.Page, filter.PageSize));
        }

        public Task<PublicDepartureDetailDto?> GetPublicDepartureDetailAsync(
            string departureId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<PublicDepartureDetailDto?>(null);
    }
}
