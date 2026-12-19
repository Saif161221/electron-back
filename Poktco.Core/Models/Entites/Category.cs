using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Poktco.Core.Models.Entites
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? ImageId { get; set; }
        public Image? Image { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
