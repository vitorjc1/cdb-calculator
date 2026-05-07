using System.ComponentModel.DataAnnotations;

namespace CdbCalculator.Api.Contracts.Requests;

public sealed class CalculateCdbRequest : IValidatableObject
{
    public required decimal InitialValue { get; init; }

    public required int Months { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (InitialValue <= 0)
        {
            yield return new ValidationResult(
                "The initial value must be positive.",
                [nameof(InitialValue)]);
        }

        if (Months <= 1)
        {
            yield return new ValidationResult(
                "The term must be greater than 1 month.",
                [nameof(Months)]);
        }
    }
}
