using CdbCalculator.Api.Configuration.Options;
using CdbCalculator.Api.Configuration.Validation;

namespace CdbCalculator.Tests.Configuration;

public sealed class CdbCalculationOptionsValidatorTests
{
    [Fact]
    public void ValidateShouldRejectInvalidCdiMonthlyRate()
    {
        var options = CreateValidOptions() with { CdiMonthlyRate = 0 };
        var validator = CreateValidator();

        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
    }

    [Fact]
    public void ValidateShouldRejectInvalidBankCdiMultiplier()
    {
        var options = CreateValidOptions() with { BankCdiMultiplier = 0 };
        var validator = CreateValidator();

        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
    }

    [Fact]
    public void ValidateShouldRejectInvalidTaxBrackets()
    {
        var options = CreateValidOptions() with
        {
            TaxBrackets = [new CdbTaxBracketOptions { MaxMonths = 6, Rate = 0.225m }],
        };

        var validator = CreateValidator();
        var result = validator.Validate(null, options);

        Assert.True(result.Failed);
    }

    [Fact]
    public void ValidateShouldAcceptValidOptions()
    {
        var validator = CreateValidator();
        var result = validator.Validate(null, CreateValidOptions());

        Assert.True(result.Succeeded);
    }

    private static CdbCalculationOptions CreateValidOptions()
    {
        return new CdbCalculationOptions
        {
            CdiMonthlyRate = 0.009m,
            BankCdiMultiplier = 1.08m,
            TaxBrackets =
            [
                new CdbTaxBracketOptions { MaxMonths = 6, Rate = 0.225m },
                new CdbTaxBracketOptions { MaxMonths = null, Rate = 0.15m },
            ],
        };
    }

    private static CdbCalculationOptionsValidator CreateValidator()
    {
        return new CdbCalculationOptionsValidator();
    }
}
