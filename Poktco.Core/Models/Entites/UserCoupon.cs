using Poktco.Core.Models.Identity;

namespace Poktco.Core.Models.Entites
{
    public class UserCoupon
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public AppUser? User { get; set; }
        public int CouponId { get; set; }
        public Coupon? Coupon { get; set; }
        public DateTime UsedAt { get; set; } = DateTime.UtcNow;
    }
}
