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
    public class UserCouponConfiguration : IEntityTypeConfiguration<UserCoupon>
    {
        public void Configure(EntityTypeBuilder<UserCoupon> builder)
        {
            builder.HasKey(uc => uc.Id);

            builder.HasOne(uc => uc.User)
                   .WithMany(u => u.UserCoupons)
                   .HasForeignKey(uc => uc.UserId);

            builder.HasOne(uc => uc.Coupon)
                   .WithMany(c => c.UserCoupons)
                   .HasForeignKey(uc => uc.CouponId);

            builder.HasIndex(uc => new { uc.UserId, uc.CouponId }).IsUnique();

        }
    }
}
