namespace DPV.Application.Common.Interfaces;

public sealed record BookingCancellationExecuteInput(
    string BookingId,
    string BookingCode,
    string DepartureId,
    string ActorAccountId,
    int SeatsToRestore,
    bool IsPaid,
    int FeePercent,
    int RefundPercent,
    decimal FeeAmount,
    decimal RefundAmount,
    string Reason,
    DateTime CancelledAtUtc);

public interface IBookingCancellationRepository
{
    Task<DateTime?> GetDepartureStartDateUtcAsync(string departureId, CancellationToken cancellationToken = default);
    Task ExecuteCancellationAsync(BookingCancellationExecuteInput input, CancellationToken cancellationToken = default);
}
