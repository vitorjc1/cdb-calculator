namespace CdbCalculator.Api.Configuration.Options;

public sealed record CdbTaxBracketOptions
{
    public int? MaxMonths { get; init; }

    public decimal Rate { get; init; }
}
