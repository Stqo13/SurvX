using Microsoft.Extensions.DependencyInjection;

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
        return services;
    }
}
