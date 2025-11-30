using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Nominatim.API.Geocoders;
using Nominatim.API.Interfaces;
using Nominatim.API.Web;
using SurvX.Core.Implementations;
using SurvX.Core.Interfaces;
using SurvX.Infrastructure.Models;
using SurvX.Infrastructure.Repository;
using SurvX.Infrastructure.Repository.Interfaces;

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
        services.AddScoped<IProfilerService, ProfilerService>();
        services.AddScoped<IHelpPlacesService, HelpPlacesService>();
        services.AddHttpClient<IFinanceAiClient, FinanceAiClient>();
        services.AddHttpClient<IProfilerAiClient, ProfilerAiClient>();
        services.AddHttpClient();

        services.AddHttpClient<INominatimWebInterface, NominatimWebInterface>(client =>
        {
            // базовият адрес – официалния публичен Nominatim
            client.BaseAddress = new Uri("https://nominatim.openstreetmap.org/");

            // user-agent – много важно за usage policy
            client.DefaultRequestHeaders.UserAgent.ParseAdd("SurvX/1.0 (+https://survx.app)");

            // ако искаш, можеш да си сложиш и контакт email като хедър
            // client.DefaultRequestHeaders.From = "support@survx.app";
        });

        // 3) Геокодери на Nominatim – DI ще им подаде INominatimWebInterface
        services.AddTransient<IForwardGeocoder, ForwardGeocoder>();
        services.AddTransient<IReverseGeocoder, ReverseGeocoder>();

        // 4) Твоят GeoService
        services.AddTransient<IGeoService, GeoService>();

        return services;
    }
}
