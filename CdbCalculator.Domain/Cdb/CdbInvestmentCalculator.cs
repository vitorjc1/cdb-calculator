using CdbCalculator.Domain.Cdb.ValueObjects;

namespace CdbCalculator.Domain.Cdb;

public sealed class CdbInvestmentCalculator
{
    private const int CurrencyDecimalPlaces = 2;

    public CdbInvestmentCalculator(decimal cdiMonthlyRate, decimal bankCdiMultiplier, IReadOnlyList<IncomeTaxBracket> taxBrackets)
    {
        ArgumentNullException.ThrowIfNull(taxBrackets);

        if (cdiMonthlyRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(cdiMonthlyRate), "CDI monthly rate must be greater than zero.");

        if (bankCdiMultiplier <= 0)
            throw new ArgumentOutOfRangeException(nameof(bankCdiMultiplier), "Bank CDI multiplier must be greater than zero.");

        EnsureTaxBracketsAreValid(taxBrackets);

        CdiMonthlyRate = cdiMonthlyRate;
        BankCdiMultiplier = bankCdiMultiplier;
        TaxBrackets = [.. taxBrackets];
    }

    public decimal CdiMonthlyRate { get; }

    public decimal BankCdiMultiplier { get; }

    public IReadOnlyList<IncomeTaxBracket> TaxBrackets { get; }

    public CdbInvestmentResult Calculate(decimal initialInvestmentAmount, InvestmentTerm term)
    {
        if (initialInvestmentAmount <= 0)
            throw new ArgumentOutOfRangeException(nameof(initialInvestmentAmount), "Initial investment amount must be greater than zero.");

        var grossAmount = CalculateGrossAmount(initialInvestmentAmount, term);
        var taxAmount = CalculateTaxAmount(grossAmount, initialInvestmentAmount, term);
        var netAmount = grossAmount - taxAmount;

        return new CdbInvestmentResult(
            RoundCurrency(grossAmount),
            RoundCurrency(netAmount));
    }

    private decimal GetTaxRate(InvestmentTerm term)
    {
        foreach (var taxBracket in TaxBrackets)
        {
            if (taxBracket.MaxMonths is null || term.Months <= taxBracket.MaxMonths.Value)
                return taxBracket.Rate;
        }

        throw new InvalidOperationException("Tax brackets must contain an open-ended bracket.");
    }

    private static void EnsureTaxBracketsAreValid(IReadOnlyList<IncomeTaxBracket> taxBrackets)
    {
        if (taxBrackets.Count == 0)
            throw new ArgumentException("At least one tax bracket is required.", nameof(taxBrackets));

        var previousMaxMonths = 0;
        var foundOpenEndedBracket = false;

        for (var index = 0; index < taxBrackets.Count; index++)
        {
            var taxBracket = taxBrackets[index];

            if (foundOpenEndedBracket)
                throw new ArgumentException("Open-ended tax bracket must be the last bracket.", nameof(taxBrackets));

            if (taxBracket.MaxMonths is null)
            {
                foundOpenEndedBracket = true;
                continue;
            }

            if (taxBracket.MaxMonths.Value <= previousMaxMonths)
                throw new ArgumentException("Tax brackets must be ordered by month limit.", nameof(taxBrackets));

            previousMaxMonths = taxBracket.MaxMonths.Value;
        }

        if (!foundOpenEndedBracket)
            throw new ArgumentException("An open-ended tax bracket is required.", nameof(taxBrackets));
    }

    private decimal CalculateGrossAmount(decimal initialInvestmentAmount, InvestmentTerm term)
    {
        var monthlyFactor = 1 + (CdiMonthlyRate * BankCdiMultiplier);

        return initialInvestmentAmount * Pow(monthlyFactor, term.Months);
    }

    private decimal CalculateTaxAmount(decimal grossAmount, decimal initialInvestmentAmount, InvestmentTerm term)
    {
        var grossProfit = grossAmount - initialInvestmentAmount;
        var taxRate = GetTaxRate(term);

        return grossProfit * taxRate;
    }

    private static decimal RoundCurrency(decimal value)
    {
        return decimal.Round(value, CurrencyDecimalPlaces, MidpointRounding.AwayFromZero);
    }

    private static decimal Pow(decimal factor, int exponent)
    {
        var result = 1m;
        var currentFactor = factor;
        var remainingExponent = exponent;

        while (remainingExponent > 0)
        {
            if ((remainingExponent & 1) == 1)
            {
                result *= currentFactor;
            }

            currentFactor *= currentFactor;
            remainingExponent >>= 1;
        }

        return result;
    }
}
