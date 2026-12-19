using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Common
{
    public class OrderQueryOptions : QueryOptions
    {
        public OrderStatus? Status { get; set; }
        public string? UserId { get; set; }

        public PaymentMethod? PaymentMethod { get; set; } 
        public bool? IsPaid { get; set; }
    }
}
