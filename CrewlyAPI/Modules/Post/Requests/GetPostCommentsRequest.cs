using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Post.Requests;

public class GetPostCommentsRequest
{
    [FromQuery(Name = "page")]
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int Page { get; init; } = 1;

    [FromQuery(Name = "parentCommentId")] 
    public int? ParentCommentId { get; init; } = null;
}