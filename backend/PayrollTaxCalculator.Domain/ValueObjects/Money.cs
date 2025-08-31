namespace PayrollTaxCalculator.Domain.ValueObjects;

public sealed class Money : IEquatable<Money>, IComparable<Money>
{
    private readonly decimal _amount;

    private Money(decimal amount)
    {
        _amount = amount;
    }

    public decimal Amount => _amount;

    public static Money From(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        }

        return new Money(Math.Round(amount, 2));
    }

    public static Money Zero => new(0);

    public Money Add(Money other)
    {
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        return new Money(_amount + other._amount);
    }

    public Money Subtract(Money other)
    {
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        var result = _amount - other._amount;
        if (result < 0)
        {
            throw new InvalidOperationException("Result cannot be negative");
        }

        return new Money(result);
    }

    public Money Multiply(decimal factor)
    {
        if (factor < 0)
        {
            throw new ArgumentException("Factor cannot be negative", nameof(factor));
        }

        return new Money(_amount * factor);
    }

    public Money Percentage(decimal percentage)
    {
        if (percentage < 0)
        {
            throw new ArgumentException("Percentage cannot be negative", nameof(percentage));
        }

        return new Money(_amount * percentage / 100m);
    }

    public bool Equals(Money? other)
    {
        if (other is null)
        {
            return false;
        }

        return _amount == other._amount;
    }

    public override bool Equals(object? obj)
    {
        return obj is Money money && Equals(money);
    }

    public override int GetHashCode()
    {
        return _amount.GetHashCode();
    }

    public int CompareTo(Money? other)
    {
        if (other is null)
        {
            return 1;
        }

        return _amount.CompareTo(other._amount);
    }

    public static bool operator ==(Money? left, Money? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(Money? left, Money? right)
    {
        return !(left == right);
    }

    public static bool operator <(Money left, Money right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        return left._amount < right._amount;
    }

    public static bool operator <=(Money left, Money right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        return left._amount <= right._amount;
    }

    public static bool operator >(Money left, Money right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        return left._amount > right._amount;
    }

    public static bool operator >=(Money left, Money right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        return left._amount >= right._amount;
    }

    public override string ToString()
    {
        return $"R$ {_amount:N2}";
    }
}
