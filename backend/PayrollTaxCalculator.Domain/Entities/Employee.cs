using PayrollTaxCalculator.Domain.ValueObjects;

namespace PayrollTaxCalculator.Domain.Entities;

public sealed class Employee
{
    private readonly List<Dependent> _dependents;

    private Employee(
        Guid id,
        string name,
        Cpf cpf,
        Money grossSalary,
        int numberOfDependents)
    {
        Id = id;
        Name = name;
        Cpf = cpf;
        GrossSalary = grossSalary;
        NumberOfDependents = numberOfDependents;
        _dependents = new List<Dependent>();
    }

    public Guid Id { get; }
    public string Name { get; }
    public Cpf Cpf { get; }
    public Money GrossSalary { get; }
    public int NumberOfDependents { get; }
    public IReadOnlyList<Dependent> Dependents => _dependents.AsReadOnly();

    public static Employee Create(
        string name,
        Cpf cpf,
        Money grossSalary,
        int numberOfDependents = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty", nameof(name));
        }

        if (cpf == null)
        {
            throw new ArgumentNullException(nameof(cpf));
        }

        if (grossSalary == null)
        {
            throw new ArgumentNullException(nameof(grossSalary));
        }

        if (numberOfDependents < 0)
        {
            throw new ArgumentException("Number of dependents cannot be negative", nameof(numberOfDependents));
        }

        return new Employee(
            Guid.NewGuid(),
            name,
            cpf,
            grossSalary,
            numberOfDependents);
    }

    public void AddDependent(Dependent dependent)
    {
        if (dependent == null)
        {
            throw new ArgumentNullException(nameof(dependent));
        }

        if (_dependents.Count >= NumberOfDependents)
        {
            throw new InvalidOperationException($"Cannot add more dependents. Maximum allowed: {NumberOfDependents}");
        }

        _dependents.Add(dependent);
    }

    public void RemoveDependent(Guid dependentId)
    {
        var dependent = _dependents.FirstOrDefault(d => d.Id == dependentId);
        if (dependent != null)
        {
            _dependents.Remove(dependent);
        }
    }
}
