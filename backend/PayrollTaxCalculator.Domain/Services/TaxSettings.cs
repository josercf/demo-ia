namespace PayrollTaxCalculator.Domain.Services;

public sealed class TaxSettings
{
    public const string SectionName = "TaxSettings";

    public decimal DependentDeductionAmount { get; init; }
    public decimal InssMaximumContribution { get; init; }
    public List<InssBracket> InssBrackets { get; init; } = [];
    public List<IncomeTaxBracket> IncomeTaxBrackets { get; init; } = [];
}

public sealed record InssBracket(decimal MinValue, decimal MaxValue, decimal Rate);
public sealed record IncomeTaxBracket(decimal MinValue, decimal MaxValue, decimal Rate, decimal Deduction);
