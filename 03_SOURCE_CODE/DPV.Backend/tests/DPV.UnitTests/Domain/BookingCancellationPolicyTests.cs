using DPV.Domain.Common;

namespace DPV.UnitTests.Domain;

public sealed class BookingCancellationPolicyTests
{
    private static readonly DateTime BaseNow = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Evaluate_Before15Days_ShouldAllowFullRefund()
    {
        var result = BookingCancellationPolicy.Evaluate(BaseNow.AddDays(16), BaseNow, 10_000_000m, isPaid: true);

        Assert.True(result.CanCancel);
        Assert.Equal(0, result.FeePercent);
        Assert.Equal(100, result.RefundPercent);
        Assert.Equal(0m, result.FeeAmount);
        Assert.Equal(10_000_000m, result.RefundAmount);
    }

    [Fact]
    public void Evaluate_8To14Days_ShouldCharge30PercentAndRefund70Percent()
    {
        var result = BookingCancellationPolicy.Evaluate(BaseNow.AddDays(10), BaseNow, 10_000_000m, isPaid: true);

        Assert.True(result.CanCancel);
        Assert.Equal(30, result.FeePercent);
        Assert.Equal(70, result.RefundPercent);
        Assert.Equal(3_000_000m, result.FeeAmount);
        Assert.Equal(7_000_000m, result.RefundAmount);
    }

    [Fact]
    public void Evaluate_4To7Days_ShouldCharge50PercentAndRefund50Percent()
    {
        var result = BookingCancellationPolicy.Evaluate(BaseNow.AddDays(5), BaseNow, 10_000_000m, isPaid: true);

        Assert.True(result.CanCancel);
        Assert.Equal(50, result.FeePercent);
        Assert.Equal(50, result.RefundPercent);
        Assert.Equal(5_000_000m, result.FeeAmount);
        Assert.Equal(5_000_000m, result.RefundAmount);
    }

    [Fact]
    public void Evaluate_36HoursToUnder4Days_ShouldCharge70PercentAndRefund30Percent()
    {
        var result = BookingCancellationPolicy.Evaluate(BaseNow.AddHours(48), BaseNow, 10_000_000m, isPaid: true);

        Assert.True(result.CanCancel);
        Assert.Equal(70, result.FeePercent);
        Assert.Equal(30, result.RefundPercent);
        Assert.Equal(7_000_000m, result.FeeAmount);
        Assert.Equal(3_000_000m, result.RefundAmount);
    }

    [Fact]
    public void Evaluate_Under36Hours_ShouldBlockCancellation()
    {
        var result = BookingCancellationPolicy.Evaluate(BaseNow.AddHours(35.5), BaseNow, 10_000_000m, isPaid: true);

        Assert.False(result.CanCancel);
        Assert.Equal(100, result.FeePercent);
        Assert.Equal(0, result.RefundPercent);
        Assert.Equal(0m, result.RefundAmount);
        Assert.NotNull(result.ReasonIfBlocked);
    }

    [Fact]
    public void Evaluate_UnpaidBookingBefore36Hours_ShouldAllowFreeCancellation()
    {
        var result = BookingCancellationPolicy.Evaluate(BaseNow.AddHours(40), BaseNow, 10_000_000m, isPaid: false);

        Assert.True(result.CanCancel);
        Assert.Equal(0, result.FeePercent);
        Assert.Equal(0m, result.FeeAmount);
        Assert.Equal(0m, result.RefundAmount);
    }
}
