using PayrollTaxCalculator.Domain.Entities;

namespace PayrollTaxCalculator.Domain.Services;

public interface IIncomeTaxCalculator
{
    IncomeTaxCalculation Calculate(Employee employee);
}
