using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Shop.Requests;

public class ApplyItemRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int PurchaseId { get; set; }
}
