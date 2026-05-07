using CdbCalculator.Api.Configuration.Options;
using Microsoft.Extensions.Options;

namespace CdbCalculator.Api.Configuration.Validation;

public sealed class CdbCalculationOptionsValidator : IValidateOptions<CdbCalculationOptions>
{
    public ValidateOptionsResult Validate(string? name, CdbCalculationOptions options)
    {
        try
        {
            _ = options.ToInvestmentCalculator();
        }
        catch (ArgumentException exception)
        {
            return ValidateOptionsResult.Fail(exception.Message);
        }

        return ValidateOptionsResult.Success;
    }
}
