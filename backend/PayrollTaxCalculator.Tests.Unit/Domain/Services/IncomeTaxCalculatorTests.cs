using FluentAssertions;
using PayrollTaxCalculator.Domain.Entities;
using PayrollTaxCalculator.Domain.Services;
using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Tests.Unit.Domain.Services;

public sealed class IncomeTaxCalculatorTests
{
    private readonly IncomeTaxCalculator _calculator = new();

    [Theory]
    [InlineData(1500, 113.82, 0, 0, 1386.18)]
    [InlineData(3000, 258.82, 0, 36.15, 2705.03)]
    [InlineData(5000, 518.82, 0, 345.50, 4135.68)]
    [InlineData(10000, 908.85, 0, 1604.07, 7487.08)]
    public void Calculate_ShouldReturnCorrectValues(
        decimal grossSalary,
        decimal expectedInss,
        int dependents,
        decimal expectedIncomeTax,
        decimal expectedNetSalary)
    {
        var employee = Employee.Create(
            "John Doe",
            Cpf.From("12345678909"),
            Money.From(grossSalary),
            dependents);

        var result = _calculator.Calculate(employee);

        result.Should().NotBeNull();
        result.InssDeduction.Amount.Should().BeApproximately(expectedInss, 0.01m);
        result.IncomeTax.Amount.Should().BeApproximately(expectedIncomeTax, 0.01m);
        result.NetSalary.Amount.Should().BeApproximately(expectedNetSalary, 0.01m);
    }

    [Fact]
    public void Calculate_ShouldApplyDependentDeduction()
    {
        var employeeWithDependents = Employee.Create(
            "John Doe",
            Cpf.From("12345678909"),
            Money.From(5000m),
            2);

        var employeeWithoutDependents = Employee.Create(
            "Jane Doe",
            Cpf.From("98765432100"),
            Money.From(5000m),
            0);

        var resultWithDependents = _calculator.Calculate(employeeWithDependents);
        var resultWithoutDependents = _calculator.Calculate(employeeWithoutDependents);

        resultWithDependents.DependentsDeduction.Amount.Should().Be(379.18m);
        resultWithoutDependents.DependentsDeduction.Amount.Should().Be(0m);
        resultWithDependents.IncomeTax.Amount.Should().BeLessThan(resultWithoutDependents.IncomeTax.Amount);
    }

    [Fact]
    public void Calculate_ShouldApplyMaximumInssContribution()
    {
        var highSalaryEmployee = Employee.Create(
            "Rich Person",
            Cpf.From("12345678909"),
            Money.From(20000m),
            0);

        var result = _calculator.Calculate(highSalaryEmployee);

        result.InssDeduction.Amount.Should().Be(908.85m);
    }

    [Fact]
    public void Calculate_ShouldReturnZeroIncomeTax_WhenBelowThreshold()
    {
        var lowSalaryEmployee = Employee.Create(
            "Low Income",
            Cpf.From("12345678909"),
            Money.From(2000m),
            0);

        var result = _calculator.Calculate(lowSalaryEmployee);

        result.IncomeTax.Amount.Should().Be(0m);
    }

    [Fact]
    public void Calculate_ShouldThrowException_WhenEmployeeIsNull()
    {
        var act = () => _calculator.Calculate(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("employee");
    }

    [Theory]
    [InlineData(2500, 7.5)]
    [InlineData(3500, 15)]
    [InlineData(4500, 22.5)]
    [InlineData(6000, 27.5)]
    public void Calculate_ShouldApplyCorrectTaxRate(decimal grossSalary, decimal expectedTaxRate)
    {
        var employee = Employee.Create(
            "Test Employee",
            Cpf.From("12345678909"),
            Money.From(grossSalary),
            0);

        var result = _calculator.Calculate(employee);

        result.TaxRate.Should().Be(expectedTaxRate);
    }
}
