using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Post.Requests;

public enum PostType
{
    team_mate_finder,
    simple_post,
    server_post_news,
    server_post_update,
    discord_server_news
}

public class CreatePostRequest : IValidatableObject
{
    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    public PostType PostType { get; init; }

    [Required(ErrorMessage = nameof(ErrorMessages.FIELD_REQUIRED))]
    [MinLength(16, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MIN) + "_16")]
    [MaxLength(1024, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_1024")]
    public string Text { get; init; } = string.Empty;

    [MaxLength(100, ErrorMessage = nameof(ErrorMessages.INVALID_LENGTH_MAX) + "_100")]
    public string? Title { get; init; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int? GameId { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int? ServerId { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int? DiscordId { get; init; }

    public bool ShowDiscord { get; init; }

    public bool Highlighted { get; init; }

    public string? PostTagIdsString { get; init; }
    
    public List<int>? PostTagIds
    {
        get
        {
            if (string.IsNullOrWhiteSpace(PostTagIdsString))
                return null;

            var list = new List<int>();
            foreach (var part in PostTagIdsString.Split(','))
            {
                if (int.TryParse(part.Trim(), out int id))
                {
                    list.Add(id);
                }
            }
            return list;
        }
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        switch (PostType)
        {
            case PostType.server_post_news:
            case PostType.server_post_update:
                if (!ServerId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_REQUIRED), [nameof(ServerId)]);

                if (DiscordId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_NOT_REQUIRED), [nameof(DiscordId)]);
                
                if (GameId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_NOT_REQUIRED), [nameof(GameId)]);
                
                if (string.IsNullOrWhiteSpace(Title))
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_REQUIRED), [nameof(Title)]);

                break;
            
            case PostType.discord_server_news:
                if (ServerId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_NOT_REQUIRED), [nameof(ServerId)]);
                
                if (GameId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_NOT_REQUIRED), [nameof(GameId)]);
                
                if (!DiscordId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_REQUIRED), [nameof(DiscordId)]);

                if (string.IsNullOrWhiteSpace(Title))
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_REQUIRED), [nameof(Title)]);
                
                break;
            
            case PostType.simple_post:
            case PostType.team_mate_finder:
                if (ServerId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_NOT_REQUIRED), [nameof(ServerId)]);
                
                if (DiscordId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_NOT_REQUIRED), [nameof(DiscordId)]);
                
                if (PostType == PostType.team_mate_finder && !GameId.HasValue)
                    yield return new ValidationResult(nameof(ErrorMessages.FIELD_REQUIRED), [nameof(GameId)]);
                
                break;
        }
    }
}