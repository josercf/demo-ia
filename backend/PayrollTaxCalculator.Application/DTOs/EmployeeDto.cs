namespace PayrollTaxCalculator.Application.DTOs;

public sealed record EmployeeDto
{
    public required string Name { get; init; }
    public required string Cpf { get; init; }
    public required decimal GrossSalary { get; init; }
    public int NumberOfDependents { get; init; }
}
