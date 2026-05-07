using System.Globalization;

namespace CdbCalculator.Domain.Cdb.ValueObjects;

public sealed record InvestmentTerm
{
    public InvestmentTerm(int months)
    {
        if (months <= 1)
            throw new ArgumentOutOfRangeException(nameof(months), "Investment term must be greater than one month.");

        Months = months;
    }

    public int Months { get; }

    public override string ToString()
    {
        return Months.ToString(CultureInfo.InvariantCulture);
    }
}
