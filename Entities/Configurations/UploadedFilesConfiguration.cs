using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entities.Configurations
{
    public class UploadedFilesConfiguration : IEntityTypeConfiguration<UploadedFiles>
    {
        public void Configure(EntityTypeBuilder<UploadedFiles> EntityTypeBuilder)
        {
            EntityTypeBuilder
                .HasOne(f => f.Uploader)
                .WithMany(u => u.UserUploadedFiles)
                .HasForeignKey(f => f.UploaderUserId)
                .OnDelete(DeleteBehavior.SetNull);

            EntityTypeBuilder
                .HasMany(f => f.Downloaders)
                .WithMany(u => u.UserDownloadedFiles);
        }
    }
}