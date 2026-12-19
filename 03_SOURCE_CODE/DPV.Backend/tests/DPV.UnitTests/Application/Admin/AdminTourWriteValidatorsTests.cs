using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;

namespace DPV.UnitTests.Application.Admin;

public sealed class AdminTourWriteValidatorsTests
{
    [Fact]
    public void Validate_NormalizesCodeAndDeduplicatesPlaces()
    {
        var request = Valid() with { Code = " tour-01 ", PlaceIds = ["507f1f77bcf86cd799439014", "507f1f77bcf86cd799439014"] };

        var result = AdminTourWriteValidators.Validate(request);

        Assert.Equal("TOUR-01", result.Code);
        Assert.Single(result.PlaceIds);
    }

    [Fact]
    public void Validate_RejectsInvalidTourDuration()
    {
        var request = Valid() with { Days = 2, Nights = 2 };

        Assert.Throws<DPV.Application.Common.Exceptions.ValidationAppException>(() => AdminTourWriteValidators.Validate(request));
    }

    private static AdminTourWriteDto Valid() => new(
        "TOUR-01", "Tour kiểm thử", "Mô tả ngắn", "Mô tả đầy đủ", 3, 2, 1_000_000m,
        null, null, 1, 20, "507f1f77bcf86cd799439011", "507f1f77bcf86cd799439012",
        null, ["507f1f77bcf86cd799439014"], []);
}
