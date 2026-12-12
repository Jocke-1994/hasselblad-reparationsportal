using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Application.Arenden;
using Reparationsportal.Application.Auth;
using Reparationsportal.Infrastructure.Arenden;
using Reparationsportal.Domain.Entiteter;
using Reparationsportal.Infrastructure.Auth;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Databas")
            ?? throw new InvalidOperationException("ConnectionStrings:Databas saknas.");
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));

        services
            .AddIdentityCore<Anvandare>(o =>
            {
                // Bara längden krävs (12 tecken, som i 06). Krav på siffror och tecken ger
                // sämre lösenord, inte bättre, och sådana fel blir svåra att förklara i formuläret.
                o.Password.RequiredLength = 12;
                o.Password.RequireDigit = false;
                o.Password.RequireLowercase = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;
                o.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>();

        // Appen startar inte utan en nyckel på minst 32 byte (krav för HS256).
        services.AddOptions<JwtInstallningar>()
            .Bind(configuration.GetSection(JwtInstallningar.Sektion))
            .Validate(j => System.Text.Encoding.UTF8.GetByteCount(j.Nyckel) >= 32,
                "Jwt:Nyckel saknas eller är kortare än 32 byte. Sätt den med dotnet user-secrets.")
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ITokenUtfardare, TokenUtfardare>();
        services.AddScoped<IArendeLager, ArendeLager>();
        services.AddScoped<Application.Matvarden.IMatvardeLager, Matvarden.MatvardeLager>();
        services.AddScoped<Seeder>();
        return services;
    }
}
