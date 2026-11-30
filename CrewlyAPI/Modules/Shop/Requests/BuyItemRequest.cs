using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Shop.Requests;

public class BuyItemRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int ItemId { get; set; }

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int TargetId { get; set; }

    public object? CustomData { get; set; }
}
