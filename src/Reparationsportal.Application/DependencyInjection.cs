using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Application.Arenden;
using Reparationsportal.Application.Auth;
using Reparationsportal.Application.Matvarden;

namespace Reparationsportal.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthTjanst>();
        // Singleton: räkningen av misslyckade inloggningar måste gälla mellan anropen (MB-5).
        services.AddSingleton<Inloggningsgrans>();
        services.AddScoped<ArendeTjanst>();
        services.AddScoped<MatvardeTjanst>();
        return services;
    }
}
