using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Payment
{
    public class CheckoutResponse
    {
        public string CheckoutId { get; set; }
        public string Integrity { get; set; }
        public string NonceId { get; set; }
    }
}
