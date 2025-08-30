namespace PayrollTaxCalculator.Application.UseCases.CalculateIncomeTax;

public interface ICalculateIncomeTaxUseCase
{
    Task<CalculateIncomeTaxResponse> ExecuteAsync(CalculateIncomeTaxRequest request, CancellationToken cancellationToken = default);
}
