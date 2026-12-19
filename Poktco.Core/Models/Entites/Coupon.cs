using Poktco.Core.Enums;

namespace Poktco.Core.Models.Entites
{
    public class Coupon
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public DiscountType DiscountType { get; set; } = DiscountType.Percentage;
        public decimal DiscountValue { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public int? MaxUsage { get; set; }
        public int UsageCount { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public string? CreatedByAdminId { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
    }
}