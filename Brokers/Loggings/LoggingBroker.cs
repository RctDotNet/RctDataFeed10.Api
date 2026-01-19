// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

namespace RctDataFeed10.Api.Brokers.Loggings;

public class LoggingBroker(ILogger<LoggingBroker> logger) : ILoggingBroker
{
    public ValueTask LogInformationAsync(string message)
    {
        logger.LogInformation("{Message}", message);
        return ValueTask.CompletedTask;
    }

    public ValueTask LogTraceAsync(string message)
    {
        logger.LogTrace("{Message}", message);
        return ValueTask.CompletedTask;
    }

    public ValueTask LogDebugAsync(string message)
    {
        logger.LogDebug("{Message}", message);
        return ValueTask.CompletedTask;
    }

    public ValueTask LogWarningAsync(string message)
    {
        logger.LogWarning("{Message}", message);
        return ValueTask.CompletedTask;
    }

    public ValueTask LogErrorAsync(Exception exception)
    {
        logger.LogError(exception, "{Message}", exception.Message);
        return ValueTask.CompletedTask;
    }

    public ValueTask LogCriticalAsync(Exception exception)
    {
        logger.LogCritical(exception, "{Message}", exception.Message);
        return ValueTask.CompletedTask;
    }
}

