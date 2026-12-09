using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Databas")
            ?? throw new InvalidOperationException("ConnectionStrings:Databas saknas.");

        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));
        return services;
    }
}
