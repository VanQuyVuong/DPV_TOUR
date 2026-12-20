namespace DPV.Domain.Common;

public sealed record BookingCancellationEvaluation(
    bool CanCancel,
    double HoursBeforeDeparture,
    int FeePercent,
    int RefundPercent,
    decimal FeeAmount,
    decimal RefundAmount,
    string TierLabel,
    string? ReasonIfBlocked);

public static class BookingCancellationPolicy
{
    public const double MinCancelHoursBeforeDeparture = 36d;

    public static BookingCancellationEvaluation Evaluate(
        DateTime departureStartUtc,
        DateTime nowUtc,
        decimal totalAmount,
        bool isPaid)
    {
        var hoursBefore = Math.Round((departureStartUtc - nowUtc).TotalHours, 2);

        if (hoursBefore < MinCancelHoursBeforeDeparture)
        {
            return new BookingCancellationEvaluation(
                CanCancel: false,
                HoursBeforeDeparture: hoursBefore,
                FeePercent: 100,
                RefundPercent: 0,
                FeeAmount: isPaid ? totalAmount : 0m,
                RefundAmount: 0m,
                TierLabel: "Dưới 36 giờ trước khởi hành (Không hỗ trợ hủy)",
                ReasonIfBlocked: $"Không thể hủy tour trong vòng 36 giờ trước giờ khởi hành (hiện chỉ còn {Math.Max(0, hoursBefore):0.#} giờ).");
        }

        int feePercent;
        string tierLabel;

        if (hoursBefore >= 360d) // >= 15 ngày
        {
            feePercent = 0;
            tierLabel = "Trước từ 15 ngày trở lên — Miễn phí hủy (Hoàn 100%)";
        }
        else if (hoursBefore >= 192d) // 8 - 14 ngày
        {
            feePercent = 30;
            tierLabel = "Từ 8 đến 14 ngày trước khởi hành — Phí hủy 30% (Hoàn 70%)";
        }
        else if (hoursBefore >= 96d) // 4 - 7 ngày
        {
            feePercent = 50;
            tierLabel = "Từ 4 đến 7 ngày trước khởi hành — Phí hủy 50% (Hoàn 50%)";
        }
        else // 36 giờ - < 4 ngày
        {
            feePercent = 70;
            tierLabel = "Từ 36 giờ đến dưới 4 ngày trước khởi hành — Phí hủy 70% (Hoàn 30%)";
        }

        var refundPercent = 100 - feePercent;
        var feeAmount = isPaid ? Math.Round(totalAmount * feePercent / 100m, 0, MidpointRounding.AwayFromZero) : 0m;
        var refundAmount = isPaid ? Math.Max(0m, totalAmount - feeAmount) : 0m;

        return new BookingCancellationEvaluation(
            CanCancel: true,
            HoursBeforeDeparture: hoursBefore,
            FeePercent: isPaid ? feePercent : 0,
            RefundPercent: isPaid ? refundPercent : 0,
            FeeAmount: feeAmount,
            RefundAmount: refundAmount,
            TierLabel: isPaid ? tierLabel : "Đơn chưa thanh toán — Hủy miễn phí trước 36 giờ",
            ReasonIfBlocked: null);
    }
}
