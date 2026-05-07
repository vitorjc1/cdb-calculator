using CdbCalculator.Domain.Cdb;
using CdbCalculator.Domain.Cdb.ValueObjects;

namespace CdbCalculator.Api.Configuration.Options;

public sealed record CdbCalculationOptions
{
    public const string SectionName = "CdbCalculation";

    public decimal CdiMonthlyRate { get; init; }

    public decimal BankCdiMultiplier { get; init; }

    public List<CdbTaxBracketOptions> TaxBrackets { get; init; } = [];

    public CdbInvestmentCalculator ToInvestmentCalculator()
    {
        var taxBrackets = TaxBrackets
            .Select(taxBracket => new IncomeTaxBracket(taxBracket.MaxMonths, taxBracket.Rate))
            .ToArray();

        return new CdbInvestmentCalculator(CdiMonthlyRate, BankCdiMultiplier, taxBrackets);
    }
}
