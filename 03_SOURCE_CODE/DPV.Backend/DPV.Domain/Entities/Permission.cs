namespace DPV.Domain.Entities;

/// <summary>
/// Pure domain entity representing an entry in the official QUYEN collection (Schema V2).
/// </summary>
public sealed class Permission
{
    public string Id { get; init; }
    public string Code { get; init; }
    public string Name { get; init; }
    public string? Group { get; init; }
    public string? Description { get; init; }

    public Permission(
        string id,
        string code,
        string name,
        string? group = null,
        string? description = null)
    {
        Id = id;
        Code = code;
        Name = name;
        Group = group;
        Description = description;
    }
}
