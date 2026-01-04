using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.API.Domain.Entities;

namespace Portfolio.API.Infrastructure.Persistence.Configurations
{
    public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
    {
        public void Configure(EntityTypeBuilder<Experience> entity)
        {
            entity.Property(x => x.Company)
                      .IsRequired()
                      .HasMaxLength(200);

            entity.Property(x => x.Role)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(x => x.Description)
                  .IsRequired()
                  .HasMaxLength(2000);

            entity.HasIndex(x => x.Order);
        }
    }
}
