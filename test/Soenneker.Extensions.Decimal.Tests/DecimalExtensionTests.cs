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
}
