using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entities.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> EntityTypeBuilder)
        {
            EntityTypeBuilder
                   .HasMany(u => u.UserUploadedFiles)
                   .WithOne(f => f.Uploader)
                   .HasForeignKey(f => f.UploaderUserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}