namespace MovieInfo.Handlers;

public class OutgoingRequestLoggingHandler(ILogger<OutgoingRequestLoggingHandler> logger) : DelegatingHandler
{
    private readonly ILogger<OutgoingRequestLoggingHandler> _logger = logger;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var started = DateTime.UtcNow;
        _logger.LogInformation("Outgoing request: {Method} {Uri}", request.Method, request.RequestUri);

        var response = await base.SendAsync(request, cancellationToken);

        var elapsed = DateTime.UtcNow - started;
        _logger.LogInformation(
            "Outgoing response: {Method} {Uri} => {StatusCode} in {ElapsedMs} ms",
            request.Method,
            request.RequestUri,
            (int)response.StatusCode,
            elapsed.TotalMilliseconds);

        return response;
    }
}
