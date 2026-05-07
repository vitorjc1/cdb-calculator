namespace CdbCalculator.Domain.Cdb.ValueObjects;

public sealed record IncomeTaxBracket
{
    public IncomeTaxBracket(int? maxMonths, decimal rate)
    {
        if (maxMonths is <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxMonths), "Tax bracket month limit must be greater than zero.");

        if (rate is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(rate), "Tax bracket rate must be between zero and one.");

        MaxMonths = maxMonths;
        Rate = rate;
    }

    public int? MaxMonths { get; }

    public decimal Rate { get; }
}
