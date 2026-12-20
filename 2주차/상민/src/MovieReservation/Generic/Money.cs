namespace MovieReservation.Generic;

public readonly record struct Money
{
    public static readonly Money Zero = Wons(0);

    public decimal Amount { get; }

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Wons(long amount) => new(amount);

    public static Money Wons(decimal amount) => new(amount);

    public static Money Sum<T>(IEnumerable<T> items, Func<T, Money> monetary) =>
        items.Aggregate(Zero, (acc, item) => acc.Plus(monetary(item)));

    public Money Plus(Money other) => new(Amount + other.Amount);

    public Money Minus(Money other) => new(Amount - other.Amount);

    public Money Times(decimal multiplier) => new(Amount * multiplier);

    public Money Divide(decimal divisor) => new(Amount / divisor);

    public bool IsLessThan(Money other) => Amount < other.Amount;

    public bool IsGreaterThanOrEqual(Money other) => Amount >= other.Amount;

    public long LongValue() => (long)Amount;

    public double DoubleValue() => (double)Amount;

    public override string ToString() => $"{Amount}원";
}
