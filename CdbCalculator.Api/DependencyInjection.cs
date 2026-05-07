using CdbCalculator.Api.Configuration.Options;
using CdbCalculator.Api.Configuration.Validation;
using CdbCalculator.Api.Errors;
using CdbCalculator.Application.Cdb;
using CdbCalculator.Domain.Cdb;
using Microsoft.Extensions.Options;

namespace CdbCalculator.Api;

public static class DependencyInjection
{
    private const string AngularDevelopmentCorsPolicy = "AngularDevelopmentCorsPolicy";

    public static IServiceCollection AddProjectDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(
                AngularDevelopmentCorsPolicy,
                policy => policy.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.AddSingleton<IValidateOptions<CdbCalculationOptions>, CdbCalculationOptionsValidator>();

        services.AddOptions<CdbCalculationOptions>()
            .Bind(configuration.GetRequiredSection(CdbCalculationOptions.SectionName))
            .ValidateOnStart();

        services.AddSingleton<CdbInvestmentCalculator>(static serviceProvider =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<CdbCalculationOptions>>().Value;

            return options.ToInvestmentCalculator();
        });

        services.AddScoped<ICalculateCdbService, CalculateCdbService>();

        return services;
    }

    public static IApplicationBuilder UseProjectCors(this IApplicationBuilder app)
    {
        app.UseCors(AngularDevelopmentCorsPolicy);

        return app;
    }
}
