namespace PayrollTaxCalculator.Application.DTOs;

public sealed record IncomeTaxCalculationDto
{
    public required EmployeeInfoDto Employee { get; init; }
    public required decimal GrossSalary { get; init; }
    public required decimal InssDeduction { get; init; }
    public required decimal DependentsDeduction { get; init; }
    public required decimal TaxableIncome { get; init; }
    public required decimal TaxRate { get; init; }
    public required decimal TaxDeduction { get; init; }
    public required decimal IncomeTax { get; init; }
    public required decimal NetSalary { get; init; }
    public required DateTime CalculatedAt { get; init; }
}

public sealed record EmployeeInfoDto
{
    public required string Name { get; init; }
    public required string Cpf { get; init; }
    public required int NumberOfDependents { get; init; }
}
