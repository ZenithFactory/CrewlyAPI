using CrewlyAPI.Shared.Services.File;

namespace CrewlyAPI.Shared.Mappers;

public static partial class ResponseMapper
{
    private static string? ResolveImagePath(IFileService fileService, string preferredDirectory, string? storedValue)
    {
        if (string.IsNullOrWhiteSpace(storedValue))
            return null;

        var normalizedValue = storedValue.Replace("\\", "/").TrimStart('/');

        if (normalizedValue.Contains('/'))
            return fileService.GetValidFilePath($"/{normalizedValue}");

        return fileService.GetValidFilePath($"{preferredDirectory.TrimEnd('/')}/{normalizedValue}");
    }
}