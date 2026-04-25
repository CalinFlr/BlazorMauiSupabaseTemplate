using System.Diagnostics;
using AppName.Application.Abstractions;

namespace AppName.Application.Common.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger,
    ICurrentUserProvider currentUser)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var requestName = typeof(TRequest).Name;
        var userId = currentUser.UserId;
        var correlationId = Activity.Current?.Id ?? Guid.NewGuid().ToString("N")[..12];
        var stopwatch = Stopwatch.StartNew();

        using (logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["RequestName"] = requestName,
        }))
        {
            logger.LogInformation(
                "Handling {RequestName} for user {UserId} [{CorrelationId}]",
                requestName, userId, correlationId);

            try
            {
                var response = await next();

                stopwatch.Stop();
                logger.LogInformation(
                    "Handled {RequestName} in {ElapsedMs}ms for user {UserId} [{CorrelationId}]",
                    requestName, stopwatch.ElapsedMilliseconds, userId, correlationId);

                return response;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogError(
                    ex,
                    "Error handling {RequestName} after {ElapsedMs}ms for user {UserId} [{CorrelationId}]",
                    requestName, stopwatch.ElapsedMilliseconds, userId, correlationId);
                throw;
            }
        }
    }
}
