using PayrollTaxCalculator.Application.DTOs;
using PayrollTaxCalculator.Domain.Entities;
using PayrollTaxCalculator.Domain.Services;
using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Application.UseCases.CalculateIncomeTax;

public sealed class CalculateIncomeTaxUseCase : ICalculateIncomeTaxUseCase
{
    private readonly IIncomeTaxCalculator _calculator;

    public CalculateIncomeTaxUseCase(IIncomeTaxCalculator calculator)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public Task<CalculateIncomeTaxResponse> ExecuteAsync(
        CalculateIncomeTaxRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var cpf = Cpf.From(request.Cpf);
        var grossSalary = Money.From(request.GrossSalary);

        var employee = Employee.Create(
            request.Name,
            cpf,
            grossSalary,
            request.NumberOfDependents);

        var calculation = _calculator.Calculate(employee);

        var response = new CalculateIncomeTaxResponse
        {
            Calculation = MapToDto(calculation)
        };

        return Task.FromResult(response);
    }

    private static IncomeTaxCalculationDto MapToDto(IncomeTaxCalculation calculation)
    {
        return new IncomeTaxCalculationDto
        {
            Employee = new EmployeeInfoDto
            {
                Name = calculation.Employee.Name,
                Cpf = calculation.Employee.Cpf.ToFormattedString(),
                NumberOfDependents = calculation.Employee.NumberOfDependents
            },
            GrossSalary = calculation.GrossSalary.Amount,
            InssDeduction = calculation.InssDeduction.Amount,
            DependentsDeduction = calculation.DependentsDeduction.Amount,
            TaxableIncome = calculation.TaxableIncome.Amount,
            TaxRate = calculation.TaxRate,
            TaxDeduction = calculation.TaxDeduction.Amount,
            IncomeTax = calculation.IncomeTax.Amount,
            NetSalary = calculation.NetSalary.Amount,
            CalculatedAt = calculation.CalculatedAt
        };
    }
}
