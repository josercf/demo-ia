using PayrollTaxCalculator.Application.DTOs;

namespace PayrollTaxCalculator.Application.UseCases.CalculateIncomeTax;

public sealed record CalculateIncomeTaxResponse
{
    public required IncomeTaxCalculationDto Calculation { get; init; }
}
