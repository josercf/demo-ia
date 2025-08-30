using FluentAssertions;
using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Tests.Unit.Domain.ValueObjects;

public sealed class MoneyTests
{
    [Fact]
    public void From_ShouldCreateMoneyWithValidAmount()
    {
        var money = Money.From(100.50m);

        money.Amount.Should().Be(100.50m);
    }

    [Fact]
    public void From_ShouldRoundToTwoDecimalPlaces()
    {
        var money = Money.From(100.556m);

        money.Amount.Should().Be(100.56m);
    }

    [Fact]
    public void From_ShouldThrowException_WhenAmountIsNegative()
    {
        var act = () => Money.From(-10m);

        act.Should().Throw<ArgumentException>()
            .WithMessage("Amount cannot be negative*");
    }

    [Fact]
    public void Add_ShouldReturnCorrectSum()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(50m);

        var result = money1.Add(money2);

        result.Amount.Should().Be(150m);
    }

    [Fact]
    public void Subtract_ShouldReturnCorrectDifference()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(30m);

        var result = money1.Subtract(money2);

        result.Amount.Should().Be(70m);
    }

    [Fact]
    public void Subtract_ShouldThrowException_WhenResultIsNegative()
    {
        var money1 = Money.From(50m);
        var money2 = Money.From(100m);

        var act = () => money1.Subtract(money2);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Result cannot be negative");
    }

    [Fact]
    public void Multiply_ShouldReturnCorrectProduct()
    {
        var money = Money.From(100m);

        var result = money.Multiply(1.5m);

        result.Amount.Should().Be(150m);
    }

    [Fact]
    public void Percentage_ShouldCalculateCorrectly()
    {
        var money = Money.From(1000m);

        var result = money.Percentage(10m);

        result.Amount.Should().Be(100m);
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenAmountsAreEqual()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(100m);

        money1.Equals(money2).Should().BeTrue();
        (money1 == money2).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenAmountsAreDifferent()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(200m);

        money1.Equals(money2).Should().BeFalse();
        (money1 != money2).Should().BeTrue();
    }

    [Theory]
    [InlineData(100, 200, true)]
    [InlineData(200, 100, false)]
    [InlineData(100, 100, false)]
    public void LessThan_ShouldCompareCorrectly(decimal amount1, decimal amount2, bool expected)
    {
        var money1 = Money.From(amount1);
        var money2 = Money.From(amount2);

        (money1 < money2).Should().Be(expected);
    }

    [Theory]
    [InlineData(100, 200, true)]
    [InlineData(200, 100, false)]
    [InlineData(100, 100, true)]
    public void LessThanOrEqual_ShouldCompareCorrectly(decimal amount1, decimal amount2, bool expected)
    {
        var money1 = Money.From(amount1);
        var money2 = Money.From(amount2);

        (money1 <= money2).Should().Be(expected);
    }

    [Fact]
    public void ToString_ShouldFormatCorrectly()
    {
        var money = Money.From(1234.56m);

        money.ToString().Should().Be("R$ 1,234.56");
    }
}
