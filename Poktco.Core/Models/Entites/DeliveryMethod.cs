using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Entites
{
    public class DeliveryMethod
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty; 

        public string? Description { get; set; }
        public decimal Price { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
