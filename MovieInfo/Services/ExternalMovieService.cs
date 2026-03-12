using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using MovieInfo.Models;

namespace MovieInfo.Services;

public class ExternalMovieService(HttpClient httpClient, IConfiguration configuration, ILogger<ExternalMovieService> logger) : IExternalMovieService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<ExternalMovieService> _logger = logger;
    private readonly string _apiKey = configuration["ExternalMovieApi:ApiKey"] ?? string.Empty;

    public async Task<IEnumerable<ExternalMovieDto>> SearchMoviesAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query) || string.IsNullOrWhiteSpace(_apiKey))
        {
            return Array.Empty<ExternalMovieDto>();
        }

        var encoded = WebUtility.UrlEncode(query.Trim());
        var response = await _httpClient.GetAsync($"?apikey={_apiKey}&s={encoded}", cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<OmdbSearchResponse>(stream, JsonOptions, cancellationToken);

        if (payload is null || !string.Equals(payload.Response, "True", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("External API returned no results for search query: {Query}. Error: {Error}", query, payload?.Error);
            return Array.Empty<ExternalMovieDto>();
        }

        return payload.Search ?? [];
    }

    public async Task<ExternalMovieDto?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(_apiKey))
        {
            return null;
        }

        var encoded = WebUtility.UrlEncode(name.Trim());
        var response = await _httpClient.GetAsync($"?apikey={_apiKey}&t={encoded}&plot=short", cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<OmdbTitleResponse>(stream, JsonOptions, cancellationToken);

        if (payload is null || !string.Equals(payload.Response, "True", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("External API returned no title for name: {Name}. Error: {Error}", name, payload?.Error);
            return null;
        }

        return new ExternalMovieDto
        {
            ImdbId = payload.ImdbId ?? string.Empty,
            Title = payload.Title ?? string.Empty,
            Year = payload.Year ?? string.Empty,
            Type = payload.Type ?? string.Empty,
            Poster = payload.Poster ?? string.Empty,
            Plot = payload.Plot
        };
    }

    private class OmdbSearchResponse
    {
        [JsonPropertyName("Search")]
        public List<ExternalMovieDto>? Search { get; set; }

        [JsonPropertyName("Response")]
        public string? Response { get; set; }

        [JsonPropertyName("Error")]
        public string? Error { get; set; }
    }

    private class OmdbTitleResponse
    {
        [JsonPropertyName("Title")]
        public string? Title { get; set; }

        [JsonPropertyName("Year")]
        public string? Year { get; set; }

        [JsonPropertyName("Type")]
        public string? Type { get; set; }

        [JsonPropertyName("Poster")]
        public string? Poster { get; set; }

        [JsonPropertyName("Plot")]
        public string? Plot { get; set; }

        [JsonPropertyName("imdbID")]
        public string? ImdbId { get; set; }

        [JsonPropertyName("Response")]
        public string? Response { get; set; }

        [JsonPropertyName("Error")]
        public string? Error { get; set; }
    }
}
