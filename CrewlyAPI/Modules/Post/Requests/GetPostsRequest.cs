using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Modules.Post.Requests;

public enum PostTypes
{
    [JsonPropertyName("all")]
    All,
    
    [JsonPropertyName("team-mate-finder")]
    TeamMateFinder,
    
    [JsonPropertyName("simple-post")]
    SimplePost,
    
    [JsonPropertyName("discord")]
    Discord,
    
    [JsonPropertyName("server")]
    Server,
    
    [JsonPropertyName("server-news")]
    ServerNews
}

public class GetPostsRequest
{
    [FromQuery(Name = "page")]
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = nameof(ErrorMessages.MUST_BE_GREATER_THAN_0))]
    public int Page { get; init; } = 1;
    
    [FromQuery(Name = "tags")]
    public string? Tags { get; init; }
    
    [FromQuery(Name = "type")]
    public string? Type { get; init; }
    
    [FromQuery(Name = "gameId")]
    public int? GameId { get; init; }
    
    [FromQuery(Name = "search")]
    public string? Search { get; init; }
    
    [FromQuery(Name = "username")]
    public string? Username { get; init; }
}