using EuyunMakkah.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EuyunMakkah.Data.EntityFrameworkCore.Configurations
{
    internal class DetectedImageConfiguration : IEntityTypeConfiguration<DetectedImage>
    {
        public void Configure(EntityTypeBuilder<DetectedImage> builder)
        {
            builder.HasKey(x => x.Id);
            builder.OwnsOne(x => x.Location);
        }
    }
}
