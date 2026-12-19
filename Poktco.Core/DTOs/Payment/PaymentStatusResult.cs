using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Payment
{
    public class PaymentStatusResult
    {
        public bool IsPaid { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }
}
