using AgencySettlement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgencySettlement.Infrastructure.Persistence.Configurations;

public class AgencyBookletItemConfiguration
    : IEntityTypeConfiguration<AgencyBookletItem>
{
    public void Configure(EntityTypeBuilder<AgencyBookletItem> builder)
    {
        builder.ToTable("AgencyBookletItems");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.AgencyBookletId);
    }
}