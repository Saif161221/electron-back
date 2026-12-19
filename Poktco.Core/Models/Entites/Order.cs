using Poktco.Core.Enums;
using Poktco.Core.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Entites
{
    public class Order
    {
        public int Id { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? ShipDate { get; set; }
        
        public decimal TotalAmount { get; set; }
        public decimal SubTotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }       // الضريبة (15% من بعد الخصم)
        public decimal DeliveryPrice { get; set; }   // من جدول DeliveryMethod
        public decimal FinalPrice { get; set; }      // السعر النهائي


        //public string? TrackingNumber { get; set; }
        public Payment Payment { get; set; }
        public string? UserId { get; set; }
        public AppUser? User { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;


        public int? AddressId { get; set; }
        public Address? Address { get; set; }

        public int? PhoneNumberId { get; set; }
        public PhoneNumber? PhoneNumber { get; set; }

        public int? CouponId { get; set; }
        public Coupon? Coupon { get; set; }

        public int DeliveryMethodId { get; set; }
        public DeliveryMethod? DeliveryMethod { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();


      
        //  Snapshots
        public string? PhoneNumberSnapshot { get; set; }
        public string? AddressStreetSnapshot { get; set; }
        public string? AddressCitySnapshot { get; set; }
        public string? AddressCountrySnapshot { get; set; }
    }
}
