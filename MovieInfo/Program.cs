using MovieInfo.Handlers;
using MovieInfo.Middleware;
using MovieInfo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IMovieService, MovieService>();
builder.Services.AddTransient<OutgoingRequestLoggingHandler>();
builder.Services
    .AddHttpClient<IExternalMovieService, ExternalMovieService>((sp, client) =>
    {
        var configuration = sp.GetRequiredService<IConfiguration>();
        var baseUrl = configuration["ExternalMovieApi:BaseUrl"] ?? "https://www.omdbapi.com/";
        client.BaseAddress = new Uri(baseUrl);
        client.Timeout = TimeSpan.FromSeconds(10);
    })
    .AddHttpMessageHandler<OutgoingRequestLoggingHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
