using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Order
{
    public class UpdateOrderStatusDto
    {
        public int OrderId { get; set; }

        public OrderStatus Status { get; set; }
    }
}
