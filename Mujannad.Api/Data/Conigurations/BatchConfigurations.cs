using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mujannad.Api.Entities;

namespace Mujannad.Api.Data.Conigurations;

public class BatchConfigurations : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.HasKey(b => b.Id);
        builder.HasIndex(b => b.Date).IsUnique();
    }
}
