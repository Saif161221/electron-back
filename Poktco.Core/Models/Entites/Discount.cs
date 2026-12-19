using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Entites
{
    public class Discount
    {
        public int Id { get; set; }
        public DiscountType DiscountType { get; set; }
        public decimal Value { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
