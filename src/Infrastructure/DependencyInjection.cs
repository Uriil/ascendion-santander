using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Santander.TestTask.Application.Common.Interfaces;
using Santander.TestTask.Infrastructure.BackgroundServices;
using Santander.TestTask.Infrastructure.Data;
using Santander.TestTask.Infrastructure.Services.HackerNewsService;

namespace Santander.TestTask.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddMemoryCache();
        builder.Services.AddAutoMapper(cfg =>
            cfg.AddMaps(Assembly.GetExecutingAssembly()));

        var connectionString = builder.Configuration.GetConnectionString("Santander.TestTaskDb");
        Guard.Against.Null(connectionString, message: "Connection string 'Santander.TestTaskDb' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlite(connectionString);
            options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        });

        builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        builder.Services.AddScoped<ApplicationDbContextInitialiser>();
        
        builder.Services.AddSingleton(TimeProvider.System);

        var hackerNewsBaseUri = builder.Configuration.GetValue<string>("ExternalApi:HackerNewsBaseUri");
        Guard.Against.NullOrEmpty(hackerNewsBaseUri, message: "HackerNews base uri not found.");
        builder.Services.AddHttpClient<IHackerNewsService, HackerNewsService>(config =>
        {
            config.BaseAddress = new Uri(hackerNewsBaseUri);
        });

        var syncInterval = builder.Configuration.GetValue<int>("SyncTopStoriesDurationInSeconds");
        builder.Services.AddHostedService<HackerNewsWorker>(sp=> new HackerNewsWorker(sp, sp.GetRequiredService<ILogger<HackerNewsWorker>>(), syncInterval));
    }
}
