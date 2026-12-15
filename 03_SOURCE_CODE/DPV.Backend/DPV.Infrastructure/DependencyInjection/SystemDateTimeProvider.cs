using DPV.Application.Common.Interfaces;

namespace DPV.Infrastructure.DependencyInjection;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
