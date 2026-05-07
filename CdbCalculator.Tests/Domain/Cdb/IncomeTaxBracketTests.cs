using CdbCalculator.Domain.Cdb.ValueObjects;

namespace CdbCalculator.Tests.Domain.Cdb;

public sealed class IncomeTaxBracketTests
{
    [Fact]
    public void ConstructorShouldRejectNonPositiveMonthLimit()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new IncomeTaxBracket(0, 0.225m));
    }

    [Fact]
    public void ConstructorShouldRejectRateOutsideZeroAndOne()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new IncomeTaxBracket(6, 1.1m));
    }
}
