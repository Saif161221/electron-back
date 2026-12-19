using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Entites
{
    public class Image
    {
        public int Id { get; set; }
        public string? FileUrl { get; set; }
        public string? ImageLink { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Caption { get; set; }
       
        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        //public int? CategoryId { get; set; }
        //public Category? Category { get; set; }

        //public int? BrandId { get; set; }
        //public Brand? Brand { get; set; }

        public int? SliderId { get; set; }
        public Slider? Slider { get; set; }
    }
}
