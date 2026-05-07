using CdbCalculator.Application.Cdb;
using CdbCalculator.Domain.Cdb;
using CdbCalculator.Domain.Cdb.ValueObjects;

namespace CdbCalculator.Tests.Application.Cdb;

public sealed class CalculateCdbServiceTests
{
    [Theory]
    [InlineData(0, 2)]
    [InlineData(-100, 2)]
    [InlineData(100, 0)]
    [InlineData(100, 1)]
    public void CalculateShouldRejectInvalidInput(decimal initialInvestmentAmount, int termInMonths)
    {
        var service = CreateService();
        var request = new CalculateCdbCommand(initialInvestmentAmount, termInMonths);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.Calculate(request));
    }

    [Fact]
    public void CalculateShouldDelegateBusinessCalculationToDomain()
    {
        var service = CreateService();

        var result = service.Calculate(new CalculateCdbCommand(1000m, 12));

        Assert.Equal(1123.08m, result.GrossAmount);
        Assert.Equal(1098.47m, result.NetAmount);
    }

    private static CalculateCdbService CreateService()
    {
        return new CalculateCdbService(
            new CdbInvestmentCalculator(
                0.009m,
                1.08m,
                [
                    new IncomeTaxBracket(6, 0.225m),
                    new IncomeTaxBracket(12, 0.20m),
                    new IncomeTaxBracket(24, 0.175m),
                    new IncomeTaxBracket(null, 0.15m),
                ]));
    }
}
