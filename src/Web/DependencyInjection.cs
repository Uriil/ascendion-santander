using Microsoft.AspNetCore.Mvc;
using Santander.TestTask.Infrastructure.Data;
using Santander.TestTask.Web.Settings;

namespace Santander.TestTask.Web;

public static class DependencyInjection
{
    public static void AddWebServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddOutputCache();
        builder.Services.Configure<WebCacheSettings>(
            builder.Configuration.GetSection("WebCacheSettings"));

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>();

        builder.Services.AddExceptionHandler<CustomExceptionHandler>();


        // Customise default API behaviour
        builder.Services.Configure<ApiBehaviorOptions>(options =>
            options.SuppressModelStateInvalidFilter = true);

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddOpenApiDocument((configure, sp) =>
        {
            configure.Title = "Santander.TestTask API";
        });
    }
}
