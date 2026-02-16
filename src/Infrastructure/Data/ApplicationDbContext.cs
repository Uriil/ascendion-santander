using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Santander.TestTask.Application.Common.Interfaces;
using Santander.TestTask.Domain.Entities;

namespace Santander.TestTask.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<HackerNewsItem> HackerNewsItems => Set<HackerNewsItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
