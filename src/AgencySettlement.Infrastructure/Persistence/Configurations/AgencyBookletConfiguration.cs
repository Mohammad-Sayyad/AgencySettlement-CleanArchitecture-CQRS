using AgencySettlement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgencySettlement.Infrastructure.Persistence.Configurations;

public class AgencyBookletConfiguration
    : IEntityTypeConfiguration<AgencyBooklet>
{
    public void Configure(EntityTypeBuilder<AgencyBooklet> builder)
    {
        builder.ToTable("AgencyBooklets");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PersianExecutionDate)
            .HasMaxLength(10)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(x => new
        {
            x.AgencyId,
            x.PersianExecutionDate,
            x.ActiveRangeNumber
        })
            .IsUnique()
            .HasDatabaseName("UX_AgencyBooklets_Agency_Date_Range");

        builder.HasMany(x => x.Items)
            .WithOne(x => x.AgencyBooklet)
            .HasForeignKey(x => x.AgencyBookletId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}