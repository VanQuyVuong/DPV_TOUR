namespace DPV.Application.Features.Tours.DTOs;

public sealed record PublicTourDto(
    string Id,
    string Code,
    string Name,
    string DepartmentId,
    string Status);
