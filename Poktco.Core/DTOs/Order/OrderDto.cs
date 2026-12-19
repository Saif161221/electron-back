using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Order
{
    public class OrderDto
    {
        public int Id { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }

        public string DeliveryMethod { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }

        //public string? TrackingNumber { get; set; }
        public DateTime CreatedAt { get; set; }


        public string? PhoneNumber { get; set; }
        public string Address { get; set; } = string.Empty;


        public decimal PriceBeforeDiscount { get; set; }
        public decimal PriceAfterDiscount { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DeliveryPrice { get; set; }
        public decimal FinalPrice { get; set; }



        //User data 
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public bool IsPaid { get; set; }

    }
}
