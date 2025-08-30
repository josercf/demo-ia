using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Domain.Entities;

public sealed class Dependent
{
    private Dependent(Guid id, string name, Cpf cpf, DateTime birthDate)
    {
        Id = id;
        Name = name;
        Cpf = cpf;
        BirthDate = birthDate;
    }

    public Guid Id { get; }
    public string Name { get; }
    public Cpf Cpf { get; }
    public DateTime BirthDate { get; }

    public int Age => CalculateAge();

    private int CalculateAge()
    {
        var today = DateTime.Today;
        var age = today.Year - BirthDate.Year;
        if (BirthDate.Date > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    public static Dependent Create(string name, Cpf cpf, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty", nameof(name));
        }

        if (cpf == null)
        {
            throw new ArgumentNullException(nameof(cpf));
        }

        if (birthDate > DateTime.Today)
        {
            throw new ArgumentException("Birth date cannot be in the future", nameof(birthDate));
        }

        return new Dependent(Guid.NewGuid(), name, cpf, birthDate);
    }
}
