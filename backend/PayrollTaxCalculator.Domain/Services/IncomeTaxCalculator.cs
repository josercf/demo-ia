using Microsoft.Extensions.Options;
using PayrollTaxCalculator.Domain.Entities;
using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Domain.Services;

public sealed class IncomeTaxCalculator : IIncomeTaxCalculator
{
    private readonly TaxSettings _taxSettings;

    public IncomeTaxCalculator(IOptions<TaxSettings> taxSettings)
    {
        _taxSettings = taxSettings.Value ?? throw new ArgumentNullException(nameof(taxSettings));
    }

    public IncomeTaxCalculation Calculate(Employee employee)
    {
        if (employee == null)
        {
            throw new ArgumentNullException(nameof(employee));
        }

        var grossSalary = employee.GrossSalary;
        var inssDeduction = CalculateInss(grossSalary);
        var dependentsDeduction = CalculateDependentsDeduction(employee.NumberOfDependents);

        var taxableIncome = CalculateTaxableIncome(grossSalary, inssDeduction, dependentsDeduction);
        var (taxRate, taxDeduction) = GetIncomeTaxBracket(taxableIncome);
        var incomeTax = CalculateIncomeTax(taxableIncome, taxRate, taxDeduction);

        var netSalary = CalculateNetSalary(grossSalary, inssDeduction, incomeTax);

        return IncomeTaxCalculation.Create(
            employee,
            grossSalary,
            inssDeduction,
            dependentsDeduction,
            taxableIncome,
            taxRate,
            taxDeduction,
            incomeTax,
            netSalary);
    }

    private Money CalculateInss(Money grossSalary)
    {
        var salary = grossSalary.Amount;
        var totalContribution = 0m;

        foreach (var bracket in _taxSettings.InssBrackets)
        {
            if (salary <= bracket.MinValue)
            {
                break;
            }

            var maxValue = bracket.MaxValue;
            if (maxValue == 0) maxValue = decimal.MaxValue;

            var taxableInThisBracket = Math.Min(salary, maxValue) - bracket.MinValue;
            if (taxableInThisBracket > 0)
            {
                totalContribution += taxableInThisBracket * bracket.Rate / 100m;
            }
        }

        if (totalContribution > _taxSettings.InssMaximumContribution)
        {
            return Money.From(_taxSettings.InssMaximumContribution);
        }

        return Money.From(totalContribution);
    }

    private Money CalculateDependentsDeduction(int numberOfDependents)
    {
        return Money.From(numberOfDependents * _taxSettings.DependentDeductionAmount);
    }

    private Money CalculateTaxableIncome(Money grossSalary, Money inssDeduction, Money dependentsDeduction)
    {
        var deductions = inssDeduction.Add(dependentsDeduction);

        if (grossSalary.Amount <= deductions.Amount)
        {
            return Money.Zero;
        }

        return Money.From(grossSalary.Amount - deductions.Amount);
    }

    private (decimal rate, Money deduction) GetIncomeTaxBracket(Money taxableIncome)
    {
        var bracket = _taxSettings.IncomeTaxBrackets.First(b =>
            taxableIncome.Amount >= b.MinValue && taxableIncome.Amount <= (b.MaxValue == 999999999 ? decimal.MaxValue : b.MaxValue));

        return (bracket.Rate, Money.From(bracket.Deduction));
    }

    private Money CalculateIncomeTax(Money taxableIncome, decimal rate, Money deduction)
    {
        if (rate == 0)
        {
            return Money.Zero;
        }

        var tax = taxableIncome.Percentage(rate);

        if (tax.Amount <= deduction.Amount)
        {
            return Money.Zero;
        }

        return Money.From(tax.Amount - deduction.Amount);
    }

    private Money CalculateNetSalary(Money grossSalary, Money inssDeduction, Money incomeTax)
    {
        var totalDeductions = inssDeduction.Add(incomeTax);

        if (grossSalary.Amount <= totalDeductions.Amount)
        {
            return Money.Zero;
        }

        return Money.From(grossSalary.Amount - totalDeductions.Amount);
    }

    private sealed record InssBracket(decimal MinValue, decimal MaxValue, decimal Rate);
    private sealed record IncomeTaxBracket(decimal MinValue, decimal MaxValue, decimal Rate, decimal Deduction);
}
