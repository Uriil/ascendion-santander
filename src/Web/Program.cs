using Santander.TestTask.Application;
using Santander.TestTask.Domain;
using Santander.TestTask.Infrastructure;
using Santander.TestTask.Infrastructure.Data;
using Santander.TestTask.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddDomainServices();
builder.AddApplicationServices();
builder.AddInfrastructureServices();
builder.AddWebServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    await app.InitialiseDatabaseAsync();
}
else
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHealthChecks("/health");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSwaggerUi(settings =>
{
    settings.Path = "/api";
    settings.DocumentPath = "/api/specification.json";
});

app.UseOutputCache();
app.UseExceptionHandler(options => { });

app.Map("/", () => Results.Redirect("/api"));

app.MapEndpoints();

app.Run();

namespace Santander.TestTask.Web
{
    public partial class Program { }
}
