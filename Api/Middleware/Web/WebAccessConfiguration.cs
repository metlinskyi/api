namespace Self.Api.Middleware.Web;
/// <summary>
/// Provides configuration for HTTP access, including CORS policies and OpenAPI settings.
/// </summary>
internal static class WebAccessConfiguration
{
    private static WebAccessOptions settings = new();
    public static void ConfigureWebAccessOptions(
        this IServiceCollection services, 
        Action<WebAccessOptions> setup)
    {        
        setup.Invoke(settings);

        if (settings.EnabledOpenApi)
        {
            services.AddOpenApi();
        }

        if (settings.IsProduction)
        {
            settings.CorsPolicy = WebAccessOptions.ProductionCorsPolicy;
        }
        else
        {
            settings.CorsPolicy = WebAccessOptions.DevelopmentCorsPolicy;
        }

        services.AddCors(options =>
        {
            options.AddPolicy(settings.CorsPolicy,
                policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
        });

        services.AddHttpContextAccessor();
    }

    public static void UseWebAccess(this WebApplication webApp)
    {
        webApp.UseCors(settings.CorsPolicy);
        
        if(settings.EnabledOpenApi)
        {
            webApp.MapOpenApi();
        }
    }
}