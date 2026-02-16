using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Santander.TestTask.Domain.Entities;

namespace Santander.TestTask.Infrastructure.Data.Configurations;

public class HackerNewsItemEntityTypeConfiguration : IEntityTypeConfiguration<HackerNewsItem>
{
    public void Configure(EntityTypeBuilder<HackerNewsItem> builder)
    {
        builder.HasKey(p=> p.Id);

        builder
            .HasIndex(q => q.HackerNewsId)
            .HasDatabaseName("HackerNewsItems_HackerNewsId")
            .IsUnique();
    }
}
