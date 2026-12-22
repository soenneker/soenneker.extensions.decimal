using AwesomeAssertions;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Decimal.Tests;

public sealed class DecimalExtensionTests : UnitTest
{
    [Test]
    [Arguments(0, false, "$0.00")]
    [Arguments(0, true, "$0")]
    [Arguments(1234.56, false, "$1,234.56")]
    [Arguments(1234.56, true, "$1,235")]
    [Arguments(1234, false, "$1,234.00")]
    [Arguments(1234, true, "$1,234")]
    [Arguments(0.99, false, "$0.99")]
    [Arguments(0.99, true, "$1")]
    [Arguments(-1234.56, false, "-$1,234.56")]
    [Arguments(-1234.56, true, "-$1,235")]
    [Arguments(-0.99, false, "-$0.99")]
    [Arguments(-0.99, true, "-$1")]
    [Arguments(1000000, false, "$1,000,000.00")]
    [Arguments(1000000, true, "$1,000,000")]
    public void ToCurrencyDisplay_ShouldReturnExpectedResults(decimal value, bool excludePlaces, string expected)
    {
        // Act
        string result = value.ToCurrencyDisplay(excludePlaces);

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void ToCurrencyDisplay_ShouldHandleFractionalTruncatingProperly()
    {
        // Arrange
        const decimal value = 1234.5678m;

        // Act
        string result = value.ToCurrencyDisplay();

        // Assert
        result.Should().Be("$1,234.57");
    }

    [Test]
    public void ToCurrencyDisplay_supports_the_full_decimal_range()
    {
        decimal.MaxValue.ToCurrencyDisplay().Should().Be("$79,228,162,514,264,337,593,543,950,335.00");
        decimal.MinValue.ToCurrencyDisplay().Should().Be("-$79,228,162,514,264,337,593,543,950,335.00");
    }

    [Test]
    [Arguments(0.33, "33%")]
    [Arguments(0.335, "33.5%")]
    [Arguments(0.3333, "33.33%")]
    [Arguments(0.3333555, "33.34%")]
    [Arguments(0.5, "50%")]
    [Arguments(0.99, "99%")]
    [Arguments(1, "100%")]
    public void ToPercentDisplay_CorrectsScaling(decimal input, string expected)
    {
        // Act
        string result = input.ToPercentDisplay();

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void Percent_display_supports_the_full_decimal_range()
    {
        decimal.MaxValue.ToPercentDisplay().Should().Be("7922816251426433759354395033500%");
        decimal.MinValue.ToPercentDisplay().Should().Be("-7922816251426433759354395033500%");
        0.00125m.ToPercentDisplay().Should().Be("0.12%");
    }

    [Test]
    public void Currency_preserves_rounding_and_grouping_at_scale_boundaries()
    {
        (-999.995m).ToCurrencyDisplay().Should().Be("-$1,000.00");
        (-0.005m).ToCurrencyDisplay().Should().Be("$0.00");
        1000.50m.ToCurrencyDisplay(true).Should().Be("$1,000");
        decimal.MinValue.ToCurrencyDisplay().Should().Be("-$79,228,162,514,264,337,593,543,950,335.00");
    }

    [Test]
    public void Percent_respects_custom_separators_and_trims_only_fractional_zeros()
    {
        var original = System.Globalization.CultureInfo.CurrentCulture;
        var custom = (System.Globalization.CultureInfo)original.Clone();
        custom.NumberFormat.NumberDecimalSeparator = "::";
        custom.NumberFormat.NegativeSign = "minus";
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = custom;
            (-0.10250m).ToPercentDisplay().Should().Be("minus10::25%");
            0.1010m.ToPercentDisplay().Should().Be("10::1%");
            1.0000m.ToPercentDisplay().Should().Be("100%");
            0.00005m.ToPercentDisplay().Should().Be("0%");
            0.00015m.ToPercentDisplay().Should().Be("0::02%");
            (-1000.50m).ToCurrencyDisplay().Should().Be("-$1,000.50");
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = original;
        }
    }

    [Test]
    public void Currency_groups_across_significand_boundaries()
    {
        (-42949672.95m).ToCurrencyDisplay().Should().Be("-$42,949,672.95");
        42949672.96m.ToCurrencyDisplay().Should().Be("$42,949,672.96");
        184467440737095516.15m.ToCurrencyDisplay().Should().Be("$184,467,440,737,095,516.15");
        18446744073709551616m.ToCurrencyDisplay(true).Should().Be("$18,446,744,073,709,551,616");
        (-1000001.1m).ToCurrencyDisplay().Should().Be("-$1,000,001.10");
    }
}
