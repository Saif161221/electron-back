using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection.Emit;

namespace Poktco.Repository.Data.Config
{
    public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
    {
        public void Configure(EntityTypeBuilder<Discount> builder)
        {
            builder.HasKey(d => d.Id);

            builder.HasOne(d => d.Product)
                   .WithOne(p => p.Discount)
                   .HasForeignKey<Discount>(d => d.ProductId);


            builder.Property(d => d.Value)
                   .HasColumnType("decimal(18,2)");

        }
    }
}
