using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Shared.Services.Blup.Requests;

public class GiveBlupRequest : IValidatableObject
{
    [Required]
    public int Amount { get; init; } = 1;

    [Required]
    public bool IsGift { get; init; } = false;

    private static readonly int[] AllowedAmounts = [1, 3, 6];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!AllowedAmounts.Contains(Amount))
        {
            yield return new ValidationResult(
                ResponseMessages.Get().Error.INVALID_BLUP_AMOUNT,
                [nameof(Amount)]
            );
        }
    }
}