using SurvX.Core.Implementations;
using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Repository.Interfaces;
using SurvX.Infrastructure.Repository;

namespace SurvX.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterRepositories(
                this IServiceCollection services)
    {
        services.AddScoped<IRepository<BudgetPeriod, int>, Repository<BudgetPeriod, int>>();
        services.AddScoped<IRepository<Expense, int>, Repository<Expense, int>>();

        return services;
    }

    public static IServiceCollection RegisterUserDefinedServices(
        this IServiceCollection services)
    {
        services.AddScoped<IRouteService, RouteService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<ISavingsPlanService, SavingsPlanService>();
        services.AddScoped<IFinanceAdviceService, FinanceAdviceService>();
        services.AddHttpClient<IFinanceAiClient, FinanceAiClient>();
        services.AddHttpClient();

        return services;
    }
}
