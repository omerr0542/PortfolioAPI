using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.API.Domain.Entities;

namespace Portfolio.API.Infrastructure.Persistence.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> entity)
        {
            entity.Property(x => x.Title)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(x => x.Description)
                  .IsRequired()
                  .HasMaxLength(2000);

            entity.Property(x => x.GithubUrl)
                  .HasMaxLength(500);

            entity.Property(x => x.LiveUrl)
                  .HasMaxLength(500);

            entity.HasIndex(x => x.Order);
        }
    }
}
