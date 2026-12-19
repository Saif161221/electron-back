using Poktco.Core.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Favorite
{
    public class FavoriteDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        public int ProductId { get; set; }
        //public string? ProductName { get; set; }
        //public string? ProductImage { get; set; }
        public ProductDto? Product { get; set; }

    }

}
