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
    public class PhoneNumberConfiguration : IEntityTypeConfiguration<PhoneNumber>
    {
        public void Configure(EntityTypeBuilder<PhoneNumber> builder)
        {
            //builder.Property(p => p.CountryCode)
            //       .IsRequired()
            //       .HasMaxLength(10);

            builder.Property(p => p.Number)
                   .IsRequired()
                   .HasMaxLength(15);

            builder.Property(p => p.IsPrimary)
                   .IsRequired();

            builder.HasOne(p => p.AppUser)
                   .WithMany(u => u.PhoneNumbers)
                   .HasForeignKey(p => p.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
