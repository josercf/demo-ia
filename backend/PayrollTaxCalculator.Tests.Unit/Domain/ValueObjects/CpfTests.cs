using FluentAssertions;
using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Tests.Unit.Domain.ValueObjects;

public sealed class CpfTests
{
    [Theory]
    [InlineData("12345678909")]
    [InlineData("123.456.789-09")]
    [InlineData("123 456 789 09")]
    public void From_ShouldCreateCpf_WhenValid(string value)
    {
        var cpf = Cpf.From(value);

        cpf.Should().NotBeNull();
        cpf.Value.Should().Be("12345678909");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void From_ShouldThrowException_WhenEmpty(string? value)
    {
        var act = () => Cpf.From(value);

        act.Should().Throw<ArgumentException>()
            .WithMessage("CPF cannot be empty*");
    }

    [Theory]
    [InlineData("123456789")]
    [InlineData("1234567890123")]
    [InlineData("abc123456789")]
    public void From_ShouldThrowException_WhenInvalidFormat(string value)
    {
        var act = () => Cpf.From(value);

        act.Should().Throw<ArgumentException>()
            .WithMessage("Invalid CPF format*");
    }

    [Theory]
    [InlineData("11111111111")]
    [InlineData("00000000000")]
    [InlineData("12345678901")]
    public void From_ShouldThrowException_WhenInvalidCpf(string value)
    {
        var act = () => Cpf.From(value);

        act.Should().Throw<ArgumentException>()
            .WithMessage("Invalid CPF*");
    }

    [Fact]
    public void ToFormattedString_ShouldReturnFormattedCpf()
    {
        var cpf = Cpf.From("12345678909");

        var formatted = cpf.ToFormattedString();

        formatted.Should().Be("123.456.789-09");
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenCpfsAreEqual()
    {
        var cpf1 = Cpf.From("12345678909");
        var cpf2 = Cpf.From("123.456.789-09");

        cpf1.Equals(cpf2).Should().BeTrue();
        (cpf1 == cpf2).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenCpfsAreDifferent()
    {
        var cpf1 = Cpf.From("12345678909");
        var cpf2 = Cpf.From("98765432100");

        cpf1.Equals(cpf2).Should().BeFalse();
        (cpf1 != cpf2).Should().BeTrue();
    }

    [Fact]
    public void ToString_ShouldReturnFormattedCpf()
    {
        var cpf = Cpf.From("12345678909");

        cpf.ToString().Should().Be("123.456.789-09");
    }
}
