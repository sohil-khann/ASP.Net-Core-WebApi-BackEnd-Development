using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using WebDemo.Controllers;
using WebDemo.Data;
using WebDemo.Helpers;
using WebDemo.Services;
using WebDemo.Settings;

namespace WebDemo.Tests.TestHelpers
{
    public static class TestFactory
    {
        public static AppDbContext CreateDbContext(string databaseName)
        {
            DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            return new AppDbContext(options);
        }

        public static CacheService CreateCacheService()
        {
            ServiceCollection services = new ServiceCollection();
            services.AddDistributedMemoryCache();
            ServiceProvider provider = services.BuildServiceProvider();
            IDistributedCache cache = provider.GetRequiredService<IDistributedCache>();

            return new CacheService(cache);
        }

        public static AuthService CreateAuthService(AppDbContext dbContext)
        {
            JwtSettings jwtSettings = new JwtSettings
            {
                Key = "ThisIsMyVeryLongSecretKeyForFundooNotesJwt12345",
                Issuer = "FundooNotesApi",
                Audience = "FundooNotesUsers",
                ExpireMinutes = 120
            };

            EmailSettings emailSettings = new EmailSettings
            {
                FromEmail = "sender@example.com",
                FromPassword = "password",
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true
            };

            JwtTokenHelper jwtTokenHelper = new JwtTokenHelper(Options.Create(jwtSettings));
            EmailService emailService = new EmailService(Options.Create(emailSettings), NullLogger<EmailService>.Instance);
            CacheService cacheService = CreateCacheService();

            return new AuthService(dbContext, jwtTokenHelper, emailService, cacheService);
        }

        public static NoteService CreateNoteService(AppDbContext dbContext)
        {
            return new NoteService(dbContext, CreateCacheService());
        }

        public static LabelService CreateLabelService(AppDbContext dbContext)
        {
            return new LabelService(dbContext, CreateNoteService(dbContext));
        }

        public static CollaboratorService CreateCollaboratorService(AppDbContext dbContext)
        {
            EmailSettings emailSettings = new EmailSettings
            {
                FromEmail = "sender@example.com",
                FromPassword = "password",
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true
            };

            EmailService emailService = new EmailService(Options.Create(emailSettings), NullLogger<EmailService>.Instance);
            return new CollaboratorService(dbContext, emailService, CreateNoteService(dbContext));
        }

        public static ControllerContext CreateControllerContext(int userId, string email = "demo@example.com")
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email)
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "Test");
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            DefaultHttpContext httpContext = new DefaultHttpContext();
            httpContext.User = principal;
            httpContext.Session = new FakeSession();

            return new ControllerContext
            {
                HttpContext = httpContext
            };
        }
    }
}
