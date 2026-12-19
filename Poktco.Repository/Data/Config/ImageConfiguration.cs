using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Data.Config
{
    public class ImageConfiguration : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.FileUrl)
                   .HasMaxLength(500);

            builder.Property(i => i.ImageLink)
                   .HasMaxLength(500);

            builder.Property(i => i.Caption)
                   .HasMaxLength(300);

            builder.HasOne(i => i.Product)
                   .WithMany(p => p.Images)
                   .HasForeignKey(i => i.ProductId)
                   .OnDelete(DeleteBehavior.SetNull);

            //builder.HasOne(i => i.Category)
            //       .WithOne(c => c.Image)
            //       .HasForeignKey<Category>(c => c.ImageId)
            //       .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Slider)
                   .WithMany(s => s.Images)
                   .HasForeignKey(i => i.SliderId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
