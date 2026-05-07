using CdbCalculator.Domain.Cdb;
using CdbCalculator.Domain.Cdb.ValueObjects;

namespace CdbCalculator.Tests.Domain.Cdb;

public sealed class CdbInvestmentCalculatorTests
{
    [Fact]
    public void CalculateShouldCompoundMonthlyRates()
    {
        var calculation = CreateCalculator().Calculate(1000m, new InvestmentTerm(2));

        Assert.Equal(1019.53m, calculation.GrossAmount);
    }

    [Theory]
    [InlineData(1000, 2, 1019.53, 1015.14)]
    [InlineData(1000, 6, 1059.76, 1046.31)]
    [InlineData(1000, 12, 1123.08, 1098.47)]
    [InlineData(1000, 24, 1261.31, 1215.58)]
    [InlineData(1000, 36, 1416.56, 1354.07)]
    [InlineData(1234.56, 7, 1321.05, 1303.75)]
    [InlineData(2500.75, 13, 2835.85, 2777.20)]
    [InlineData(99.99, 25, 127.34, 123.24)]
    public void CalculateShouldReturnExpectedGrossAndNetAmounts(decimal initialInvestmentAmount, int termInMonths, decimal expectedGrossAmount, decimal expectedNetAmount)
    {
        var calculation = CreateCalculator().Calculate(initialInvestmentAmount, new InvestmentTerm(termInMonths));

        Assert.Equal(expectedGrossAmount, calculation.GrossAmount);
        Assert.Equal(expectedNetAmount, calculation.NetAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CalculateShouldRejectInvalidInitialInvestmentAmount(decimal initialInvestmentAmount)
    {
        var calculator = CreateCalculator();

        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.Calculate(initialInvestmentAmount, new InvestmentTerm(2)));
    }

    [Fact]
    public void ConstructorShouldRejectInvalidCdiMonthlyRate()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CdbInvestmentCalculator(0m, 1.08m, CreateTaxBrackets()));
    }

    [Fact]
    public void ConstructorShouldRejectInvalidBankCdiMultiplier()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CdbInvestmentCalculator(0.009m, 0m, CreateTaxBrackets()));
    }

    [Fact]
    public void ConstructorShouldRejectEmptyTaxBrackets()
    {
        Assert.Throws<ArgumentException>(() => new CdbInvestmentCalculator(0.009m, 1.08m, []));
    }

    [Fact]
    public void ConstructorShouldRejectNullTaxBrackets()
    {
        Assert.Throws<ArgumentNullException>(() => new CdbInvestmentCalculator(0.009m, 1.08m, null!));
    }

    [Fact]
    public void ConstructorShouldRejectUnorderedTaxBrackets()
    {
        IReadOnlyList<IncomeTaxBracket> taxBrackets = [new(12, 0.20m), new(6, 0.225m), new(null, 0.15m)];

        Assert.Throws<ArgumentException>(() => new CdbInvestmentCalculator(0.009m, 1.08m, taxBrackets));
    }

    [Fact]
    public void ConstructorShouldRejectMissingOpenEndedTaxBracket()
    {
        IReadOnlyList<IncomeTaxBracket> taxBrackets = [new(6, 0.225m), new(12, 0.20m)];

        Assert.Throws<ArgumentException>(() => new CdbInvestmentCalculator(0.009m, 1.08m, taxBrackets));
    }

    [Fact]
    public void ConstructorShouldRejectOpenEndedTaxBracketOutsideTheEnd()
    {
        IReadOnlyList<IncomeTaxBracket> taxBrackets = [new(null, 0.15m), new(24, 0.175m)];

        Assert.Throws<ArgumentException>(() => new CdbInvestmentCalculator(0.009m, 1.08m, taxBrackets));
    }

    [Fact]
    public void CalculateShouldRoundFinalAmountsAwayFromZero()
    {
        var calculation = CreateCalculator().Calculate(1234.56m, new InvestmentTerm(25));

        Assert.Equal(decimal.Round(calculation.GrossAmount, 2), calculation.GrossAmount);
        Assert.Equal(decimal.Round(calculation.NetAmount, 2), calculation.NetAmount);
    }

    private static CdbInvestmentCalculator CreateCalculator()
    {
        return new CdbInvestmentCalculator(0.009m, 1.08m, CreateTaxBrackets());
    }

    private static IReadOnlyList<IncomeTaxBracket> CreateTaxBrackets()
    {
        return
        [
            new IncomeTaxBracket(6, 0.225m),
            new IncomeTaxBracket(12, 0.20m),
            new IncomeTaxBracket(24, 0.175m),
            new IncomeTaxBracket(null, 0.15m),
        ];
    }
}
