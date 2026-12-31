using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mujannad.Api.Entities;

namespace Mujannad.Api.Data.Configurations;

public class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.HasKey(b => b.Id);

        builder.HasIndex(b => b.Date)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0"); 

        builder.HasQueryFilter(b => !b.IsDeleted);

        builder.Property(d => d.IsDeleted)
            .HasDefaultValue(false);
    }
}
