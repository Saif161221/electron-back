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
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
            public void Configure(EntityTypeBuilder<Product> builder)
            {
                builder.HasKey(p => p.Id);

                builder.Property(p => p.Name)
                       .IsRequired()
                       .HasMaxLength(200);

             builder.HasIndex(p => p.Name).IsUnique();


            builder.Property(p => p.Slug)
                       .HasMaxLength(250);

                builder.Property(p => p.Description)
                       .IsRequired();

                builder.Property(p => p.Price)
                       .HasColumnType("decimal(18,2)");

                builder.Property(p => p.SKU)
                       .HasMaxLength(100);

                builder.Property(p => p.CreatedAt)
                       .HasDefaultValueSql("GETUTCDATE()");

                builder.HasOne(p => p.Category)
                       .WithMany(c => c.Products)
                       .HasForeignKey(p => p.CategoryId)
                       .OnDelete(DeleteBehavior.SetNull);

                builder.HasOne(p => p.Brand)
                       .WithMany(b => b.Products)
                       .HasForeignKey(p => p.BrandId)
                       .OnDelete(DeleteBehavior.SetNull);

                builder.HasMany(p => p.Images)
                       .WithOne(i => i.Product)
                       .HasForeignKey(i => i.ProductId)
                       .OnDelete(DeleteBehavior.SetNull);

                builder.HasMany(p => p.Reviews)
                       .WithOne(r => r.Product)
                       .HasForeignKey(r => r.ProductId);
                
                builder.HasMany(p => p.Favorites)
                       .WithOne(f => f.Product)
                       .HasForeignKey(f => f.ProductId)
                       .OnDelete(DeleteBehavior.SetNull);

            builder.Property(p => p.MainRating)
                   .HasColumnType("decimal(18,2)");

        }
    }
}
