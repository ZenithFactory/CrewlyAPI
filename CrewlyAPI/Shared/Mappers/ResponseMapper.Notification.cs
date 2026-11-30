using System.Text.Json;
using CrewlyAPI.Models;
using CrewlyAPI.Shared.Mappers.Responses.Notification;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    public static NotificationResponse? MapToResponse(this Notification? n)
    {
        if (n is null) return null;

        object? parsedData = null;
        if (!string.IsNullOrWhiteSpace(n.Data))
        {
            try
            {
                parsedData = JsonSerializer.Deserialize<JsonElement>(n.Data);
            }
            catch
            {
                parsedData = n.Data;
            }
        }

        return new NotificationResponse
        {
            Id = n.Id,
            Title = n.Title,
            Body = n.Body,
            Type = n.Type,
            Data = parsedData,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        };
    }
}