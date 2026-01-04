using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.API.Domain.Entities;

namespace Portfolio.API.Infrastructure.Persistence.Configurations
{
    public class EducationConfiguration : IEntityTypeConfiguration<Education>
    {
        public void Configure(EntityTypeBuilder<Education> entity)
        {
            entity.Property(x => x.School)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(x => x.Degree)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(x => x.Field)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(x => x.StartYear)
                  .IsRequired();

            entity.Property(x => x.EndYear);

            entity.HasIndex(x => x.Order);
        }
    }
}
