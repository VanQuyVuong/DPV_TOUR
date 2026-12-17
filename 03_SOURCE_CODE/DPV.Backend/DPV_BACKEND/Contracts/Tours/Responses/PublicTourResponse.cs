namespace DPV_BACKEND.Contracts.Tours.Responses;

public sealed record PublicTourResponse(
    string Id,
    string Code,
    string Name,
    string DepartmentId,
    string Status);
