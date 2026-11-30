using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Post.Requests;

public class UpdatePostCommentRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    public string Text { get; init; } = string.Empty;
}