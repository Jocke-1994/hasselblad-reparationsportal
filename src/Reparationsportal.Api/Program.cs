using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Reparationsportal.Application;
using Reparationsportal.Infrastructure;
using Reparationsportal.Infrastructure.Auth;
using Reparationsportal.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
// Samma inställningar som TokenUtfardare använder, så att signering och kontroll alltid matchar.
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtInstallningar>>((o, installningar) =>
    {
        var jwt = installningar.Value;
        o.MapInboundClaims = false; // behåll namnen sub, role och verkstad
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Utfardare,
            ValidAudience = jwt.Mottagare,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Nyckel)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role",
        };
    });
builder.Services.AddAuthorization();

// G-1: en gräns för hur många anrop en inloggad användare får göra per minut (standard 100).
// Gränsen räknas per användare (sub i token), så en användare som gör massanrop påverkar inte andra.
// Anrop utan inloggning (inloggning, nytt konto, hälsa) räknas inte här: inloggningen har sin egen spärr (MB-5).
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("api", http =>
    {
        var anvandare = http.User.FindFirst("sub")?.Value;
        if (anvandare is null) return RateLimitPartition.GetNoLimiter("anonym");
        var perMinut = http.RequestServices.GetRequiredService<IConfiguration>().GetValue("Anropsgrans:PerMinut", 100);
        return RateLimitPartition.GetFixedWindowLimiter(anvandare, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = perMinut,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
        });
    });
    o.OnRejected = async (svar, avbryt) =>
    {
        svar.HttpContext.Response.Headers.RetryAfter = "60";
        await svar.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>().WriteAsync(new ProblemDetailsContext
        {
            HttpContext = svar.HttpContext,
            ProblemDetails = { Status = StatusCodes.Status429TooManyRequests, Title = "För många anrop. Försök igen om en minut." },
        });
    };
});

var app = builder.Build();

// G-2: säkerhetsrubriker på varje svar, också på fel och på den byggda frontenden.
// De sätts precis innan svaret skickas, så att de är kvar även när ett fel har gjort om svaret.
app.Use(async (http, nasta) =>
{
    http.Response.OnStarting(() =>
    {
        var rubriker = http.Response.Headers;
        rubriker.XContentTypeOptions = "nosniff";             // webbläsaren gissar inte filtyp
        rubriker.XFrameOptions = "DENY";                      // sidan får inte bäddas in (clickjacking)
        rubriker.ContentSecurityPolicy = "frame-ancestors 'none'"; // samma sak för nyare webbläsare
        rubriker["Referrer-Policy"] = "no-referrer";          // adresser med ärende-id skickas inte vidare
        return Task.CompletedTask;
    });
    await nasta();
});

// Okända fel blir ProblemDetails (500) utan stacktrace, och 401/403/404 får samma format.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Databasen skapas och migreras när appen startar, och roller och testkonton läggs in om de saknas.
// Testärendena läggs in överallt utom i integrationstesterna, som skapar sina egna.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await scope.ServiceProvider.GetRequiredService<Seeder>().KorAsync(medArenden: !app.Environment.IsEnvironment("Testing"));
}

// I Docker ligger den byggda frontenden i wwwroot (se Dockerfile). Lokalt och i testerna finns den inte,
// och då gör de här raderna ingenting.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers().RequireRateLimiting("api");

// Okända /api-adresser ger 404, och allt annat går till React, som sköter sina egna sidor (/kund, /tekniker ...).
app.Map("/api/{**resten}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

// Gör Program synlig för WebApplicationFactory i integrationstesterna.
public partial class Program;
