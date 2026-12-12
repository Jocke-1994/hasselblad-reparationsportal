using System.Text;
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

var app = builder.Build();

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
app.MapControllers();

// Okända /api-adresser ger 404, och allt annat går till React, som sköter sina egna sidor (/kund, /tekniker ...).
app.Map("/api/{**resten}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

// Gör Program synlig för WebApplicationFactory i integrationstesterna.
public partial class Program;
