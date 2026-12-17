using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV.Infrastructure.Persistence.MongoDB.Documents;

namespace DPV.Infrastructure.Persistence.MongoDB.Mappings;

public static class TourCatalogDocumentMapper
{
    public static Tour ToDomain(TourDocument doc)
    {
        var status = Enum.TryParse<TourStatus>(doc.Status, ignoreCase: false, out var parsed)
            ? parsed
            : TourStatus.INACTIVE;

        return new Tour(
            id: doc.Id.ToString(),
            code: doc.Code,
            name: doc.Name,
            departmentId: doc.DepartmentId.ToString(),
            status: status);
    }

    public static Departure ToDomain(DepartureDocument doc)
    {
        var status = Enum.TryParse<DepartureStatus>(doc.Status, ignoreCase: false, out var parsed)
            ? parsed
            : DepartureStatus.CANCELLED;

        return new Departure(
            id: doc.Id.ToString(),
            tourId: doc.TourId.ToString(),
            startDateUtc: DateTime.SpecifyKind(doc.StartDateUtc, DateTimeKind.Utc),
            capacity: doc.Capacity,
            status: status);
    }
}
