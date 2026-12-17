using DPV.Domain.Enums;

namespace DPV.Domain.Entities;

public sealed class Tour
{
    public string Id { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string DepartmentId { get; init; } = string.Empty;
    public TourStatus Status { get; init; }

    public Tour(string id, string code, string name, string departmentId, TourStatus status)
    {
        Id = id;
        Code = code;
        Name = name;
        DepartmentId = departmentId;
        Status = status;
    }

    public bool IsPublished() => Status == TourStatus.PUBLISHED;
}
