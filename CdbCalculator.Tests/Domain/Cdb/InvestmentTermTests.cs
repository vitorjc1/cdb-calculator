using CdbCalculator.Domain.Cdb.ValueObjects;

namespace CdbCalculator.Tests.Domain.Cdb;

public sealed class InvestmentTermTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-1)]
    public void ConstructorShouldRejectTermsLowerThanTwoMonths(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new InvestmentTerm(value));
    }

    [Fact]
    public void ConstructorShouldAcceptTermsGreaterThanOneMonth()
    {
        var term = new InvestmentTerm(2);

        Assert.Equal(2, term.Months);
    }
}
