using System.Text.RegularExpressions;

namespace PayrollTaxCalculator.Domain.ValueObjects;

public sealed class Cpf : IEquatable<Cpf>
{
    private readonly string _value;
    private static readonly Regex CpfRegex = new(@"^\d{11}$", RegexOptions.Compiled);

    private Cpf(string value)
    {
        _value = value;
    }

    public string Value => _value;

    public static Cpf From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("CPF cannot be empty", nameof(value));
        }

        var cleanValue = Regex.Replace(value, @"[^\d]", "");

        if (!CpfRegex.IsMatch(cleanValue))
        {
            throw new ArgumentException("Invalid CPF format", nameof(value));
        }

        if (!IsValid(cleanValue))
        {
            throw new ArgumentException("Invalid CPF", nameof(value));
        }

        return new Cpf(cleanValue);
    }

    private static bool IsValid(string cpf)
    {
        if (cpf.All(c => c == cpf[0]))
        {
            return false;
        }

        var digits = cpf.Select(c => int.Parse(c.ToString())).ToArray();

        var sum = 0;
        for (var i = 0; i < 9; i++)
        {
            sum += digits[i] * (10 - i);
        }

        var firstDigit = sum % 11 < 2 ? 0 : 11 - sum % 11;
        if (digits[9] != firstDigit)
        {
            return false;
        }

        sum = 0;
        for (var i = 0; i < 10; i++)
        {
            sum += digits[i] * (11 - i);
        }

        var secondDigit = sum % 11 < 2 ? 0 : 11 - sum % 11;
        return digits[10] == secondDigit;
    }

    public string ToFormattedString()
    {
        return $"{_value.Substring(0, 3)}.{_value.Substring(3, 3)}.{_value.Substring(6, 3)}-{_value.Substring(9, 2)}";
    }

    public bool Equals(Cpf? other)
    {
        if (other is null)
        {
            return false;
        }

        return _value == other._value;
    }

    public override bool Equals(object? obj)
    {
        return obj is Cpf cpf && Equals(cpf);
    }

    public override int GetHashCode()
    {
        return _value.GetHashCode();
    }

    public static bool operator ==(Cpf? left, Cpf? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(Cpf? left, Cpf? right)
    {
        return !(left == right);
    }

    public override string ToString()
    {
        return ToFormattedString();
    }
}
