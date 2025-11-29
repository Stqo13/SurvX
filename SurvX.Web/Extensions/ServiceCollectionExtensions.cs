using SurvX.Core.Implementations;
using SurvX.Core.Interfaces;

namespace SurvX.Common.HelperMethods.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterRepositories(
                this IServiceCollection services)
    {
        return services;
    }

    public static IServiceCollection RegisterUserDefinedServices(
        this IServiceCollection services)
    {
        services.AddScoped<IRouteService, RouteService>();

        return services;
    }
}
