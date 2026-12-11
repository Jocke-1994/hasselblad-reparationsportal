using Microsoft.Extensions.DependencyInjection;
using Reparationsportal.Application.Auth;

namespace Reparationsportal.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthTjanst>();
        return services;
    }
}
