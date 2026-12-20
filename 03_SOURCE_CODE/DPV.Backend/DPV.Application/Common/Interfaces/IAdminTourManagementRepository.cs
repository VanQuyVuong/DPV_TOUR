using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Common.Interfaces;

public interface IAdminTourManagementRepository
{
    Task<string> CreateAsync(AdminTourWriteDto tour, string actorAccountId, DateTime utcNow, CancellationToken cancellationToken = default);
    Task UpdateAsync(string tourId, AdminTourWriteDto tour, string actorAccountId, DateTime utcNow, CancellationToken cancellationToken = default);
    Task<AdminTourDeleteResultDto> DeleteOrRetireAsync(string tourId, CancellationToken cancellationToken = default);
}
