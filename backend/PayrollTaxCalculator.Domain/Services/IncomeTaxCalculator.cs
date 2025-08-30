using PayrollTaxCalculator.Domain.Entities;
using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Domain.Services;

public sealed class IncomeTaxCalculator : IIncomeTaxCalculator
{
    private const decimal DependentDeductionAmount = 189.59m;
    private const decimal InssMaximumContribution = 908.85m;

    private readonly List<InssBracket> _inssBrackets = new()
    {
        new InssBracket(0m, 1412.00m, 7.5m),
        new InssBracket(1412.01m, 2666.68m, 9m),
        new InssBracket(2666.69m, 4000.03m, 12m),
        new InssBracket(4000.04m, 7786.02m, 14m)
    };

    private readonly List<IncomeTaxBracket> _incomeTaxBrackets = new()
    {
        new IncomeTaxBracket(0m, 2259.20m, 0m, 0m),
        new IncomeTaxBracket(2259.21m, 2826.65m, 7.5m, 169.44m),
        new IncomeTaxBracket(2826.66m, 3751.05m, 15m, 381.44m),
        new IncomeTaxBracket(3751.06m, 4664.68m, 22.5m, 662.77m),
        new IncomeTaxBracket(4664.69m, decimal.MaxValue, 27.5m, 896.00m)
    };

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

        foreach (var bracket in _inssBrackets)
        {
            if (salary <= bracket.MinValue)
            {
                break;
            }

            var taxableInThisBracket = Math.Min(salary, bracket.MaxValue) - bracket.MinValue;
            if (taxableInThisBracket > 0)
            {
                totalContribution += taxableInThisBracket * bracket.Rate / 100m;
            }
        }

        if (totalContribution > InssMaximumContribution)
        {
            return Money.From(InssMaximumContribution);
        }

        return Money.From(totalContribution);
    }

    private Money CalculateDependentsDeduction(int numberOfDependents)
    {
        return Money.From(numberOfDependents * DependentDeductionAmount);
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
        var bracket = _incomeTaxBrackets.First(b =>
            taxableIncome.Amount >= b.MinValue && taxableIncome.Amount <= b.MaxValue);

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
