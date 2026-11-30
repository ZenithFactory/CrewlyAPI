using System.Data;
using Microsoft.AspNetCore.Diagnostics;
using CrewlyAPI.Shared.Exceptions;
using CrewlyAPI.Shared.Utils.ResponseMessages;

namespace CrewlyAPI.Shared.Handlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _env;
    private readonly ResponseMessagesContainer _messages = ResponseMessages.Get();

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }
    
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, responseMessage) = exception switch
        {
            BadHttpRequestException badRequestEx => (badRequestEx.StatusCode, badRequestEx.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, exception.Message),
            KeyNotFoundException => (StatusCodes.Status200OK, exception.Message),
            InvalidOperationException or ArgumentException => (StatusCodes.Status400BadRequest, exception.Message),
            DuplicateNameException => (StatusCodes.Status409Conflict, exception.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
            FileNotFoundException => (StatusCodes.Status404NotFound, _messages.Error.FILE_NOT_FOUND),
            _ => (StatusCodes.Status500InternalServerError, _messages.Error.UNEXPECTED_ERROR_HAPPEND)
        };
        
        if (statusCode >= 500)
            _logger.LogError(exception, "Server error: {Message}", exception.Message);
        else
            _logger.LogWarning("Client side error ({StatusCode}): {Message}", statusCode, exception.Message);

        httpContext.Response.StatusCode = statusCode;

        var response = new
        {
            success = false,
            message = responseMessage
        };

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}