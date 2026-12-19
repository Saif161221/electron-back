using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Order
{
    public class CreateOrderDto
    {
        public int? AddressId { get; set; }
        public int? PhoneNumberId { get; set; }
        public int DeliveryMethodId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

        public string? CouponId { get; set; }

    }

}
