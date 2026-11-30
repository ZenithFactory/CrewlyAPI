using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Post.Requests;

public class UpdatePostRequest
{
    [MinLength(3, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_3")]
    [MaxLength(100, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_100")]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(6, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_6")]
    public string Text { get; init; } = string.Empty;
}