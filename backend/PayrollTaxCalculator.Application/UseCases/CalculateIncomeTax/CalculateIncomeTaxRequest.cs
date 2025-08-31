namespace PayrollTaxCalculator.Application.UseCases.CalculateIncomeTax;

public sealed record CalculateIncomeTaxRequest
{
    public required string Name { get; init; }
    public required string Cpf { get; init; }
    public required decimal GrossSalary { get; init; }
    public int NumberOfDependents { get; init; }
}
