using System.ComponentModel.DataAnnotations;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Post.Requests;

public class CreatePostCommentRequest
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(8, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_8")]
    public string Text { get; init; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = nameof(ErrorMessages.INVALID_CREDENTIALS))]
    public int? ParentCommentId { get; init; }
}