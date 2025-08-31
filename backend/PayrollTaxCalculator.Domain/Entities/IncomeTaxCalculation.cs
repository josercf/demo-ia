using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Domain.Entities;

public sealed class IncomeTaxCalculation
{
    private IncomeTaxCalculation(
        Employee employee,
        Money grossSalary,
        Money inssDeduction,
        Money dependentsDeduction,
        Money taxableIncome,
        decimal taxRate,
        Money taxDeduction,
        Money incomeTax,
        Money netSalary)
    {
        Employee = employee;
        GrossSalary = grossSalary;
        InssDeduction = inssDeduction;
        DependentsDeduction = dependentsDeduction;
        TaxableIncome = taxableIncome;
        TaxRate = taxRate;
        TaxDeduction = taxDeduction;
        IncomeTax = incomeTax;
        NetSalary = netSalary;
        CalculatedAt = DateTime.UtcNow;
    }

    public Employee Employee { get; }
    public Money GrossSalary { get; }
    public Money InssDeduction { get; }
    public Money DependentsDeduction { get; }
    public Money TaxableIncome { get; }
    public decimal TaxRate { get; }
    public Money TaxDeduction { get; }
    public Money IncomeTax { get; }
    public Money NetSalary { get; }
    public DateTime CalculatedAt { get; }

    public static IncomeTaxCalculation Create(
        Employee employee,
        Money grossSalary,
        Money inssDeduction,
        Money dependentsDeduction,
        Money taxableIncome,
        decimal taxRate,
        Money taxDeduction,
        Money incomeTax,
        Money netSalary)
    {
        if (employee == null)
        {
            throw new ArgumentNullException(nameof(employee));
        }

        if (grossSalary == null)
        {
            throw new ArgumentNullException(nameof(grossSalary));
        }

        if (inssDeduction == null)
        {
            throw new ArgumentNullException(nameof(inssDeduction));
        }

        if (dependentsDeduction == null)
        {
            throw new ArgumentNullException(nameof(dependentsDeduction));
        }

        if (taxableIncome == null)
        {
            throw new ArgumentNullException(nameof(taxableIncome));
        }

        if (taxDeduction == null)
        {
            throw new ArgumentNullException(nameof(taxDeduction));
        }

        if (incomeTax == null)
        {
            throw new ArgumentNullException(nameof(incomeTax));
        }

        if (netSalary == null)
        {
            throw new ArgumentNullException(nameof(netSalary));
        }

        if (taxRate < 0 || taxRate > 100)
        {
            throw new ArgumentException("Tax rate must be between 0 and 100", nameof(taxRate));
        }

        return new IncomeTaxCalculation(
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
}
