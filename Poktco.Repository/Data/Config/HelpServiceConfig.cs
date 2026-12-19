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
    public class HelpServiceConfig : IEntityTypeConfiguration<HelpService>
    {
        public void Configure(EntityTypeBuilder<HelpService> builder)
        {
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(h => h.Description)
                   .HasMaxLength(500);

            builder.Property(h => h.Link)
                   .HasMaxLength(500);

            builder.HasOne(h => h.Image)
                   .WithMany() 
                   .HasForeignKey(h => h.ImageId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
