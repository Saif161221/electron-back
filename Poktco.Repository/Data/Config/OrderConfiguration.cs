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

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            // Primary Key
            builder.HasKey(o => o.Id);

            // 🔹 Relationships
            builder.HasOne(o => o.User)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(o => o.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Address)
                   .WithMany()
                   .HasForeignKey(o => o.AddressId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.PhoneNumber)
                   .WithMany()
                   .HasForeignKey(o => o.PhoneNumberId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Coupon)
                   .WithMany(c => c.Orders)
                   .HasForeignKey(o => o.CouponId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(o => o.Payment)
                   .WithOne(p => p.Order)
                   .HasForeignKey<Payment>(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.DeliveryMethod)
                   .WithMany(d => d.Orders)
                   .HasForeignKey(o => o.DeliveryMethodId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Decimal Precision Settings
            builder.Property(o => o.DeliveryPrice)
                   .HasColumnType("decimal(18,2)");

            builder.Property(o => o.DiscountAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(o => o.FinalPrice)
                   .HasColumnType("decimal(18,2)");

            builder.Property(o => o.SubTotalAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(o => o.TaxAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(o => o.TotalAmount)
                   .HasColumnType("decimal(18,2)");

            // 🔹 Snapshot Fields (Optional constraints)
            builder.Property(o => o.PhoneNumberSnapshot)
                   .HasMaxLength(20);

            builder.Property(o => o.AddressStreetSnapshot)
                   .HasMaxLength(200);

            builder.Property(o => o.AddressCitySnapshot)
                   .HasMaxLength(100);

            builder.Property(o => o.AddressCountrySnapshot)
                   .HasMaxLength(100);

            // Optional: specify table name
            builder.ToTable("Orders");
        }
    }

    #region All
    //public class OrderConfiguration : IEntityTypeConfiguration<Order>
    //{
    //    public void Configure(EntityTypeBuilder<Order> builder)
    //    {
    //        builder.HasKey(o => o.Id);

    //        builder.HasOne(o => o.User)
    //               .WithMany(u => u.Orders)
    //               .HasForeignKey(o => o.UserId)
    //               .OnDelete(DeleteBehavior.Restrict);

    //        builder.HasOne(o => o.Address)
    //               .WithMany()
    //               .HasForeignKey(o => o.AddressId)
    //               .OnDelete(DeleteBehavior.Restrict);

    //        builder.HasOne(o => o.PhoneNumber)
    //               .WithMany()
    //               .HasForeignKey(o => o.PhoneNumberId)
    //               .OnDelete(DeleteBehavior.Restrict); // To allow delete 

    //        builder.HasOne(o => o.Coupon)
    //               .WithMany(c => c.Orders)
    //               .HasForeignKey(o => o.CouponId)
    //               .OnDelete(DeleteBehavior.SetNull);

    //        builder.HasOne(o => o.Payment)
    //               .WithOne(p => p.Order)
    //               .HasForeignKey<Payment>(p => p.OrderId)
    //               .OnDelete(DeleteBehavior.Restrict);

    //        builder.Property(o => o.TotalAmount)
    //               .HasColumnType("decimal(18,2)");

    //        //  Snapshots can have max lengths if needed
    //        builder.Property(o => o.PhoneNumberSnapshot).HasMaxLength(20);
    //        builder.Property(o => o.AddressStreetSnapshot).HasMaxLength(200);
    //        builder.Property(o => o.AddressCitySnapshot).HasMaxLength(100);
    //        builder.Property(o => o.AddressCountrySnapshot).HasMaxLength(100);
    //    }
    //} 
    #endregion

}
