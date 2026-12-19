using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Favorite
{
    public class FavoriteAdminDto
    {
        public int Id { get; set; }
        public string? ProductName { get; set; }
        public string? ProductImage { get; set; }
        public string? UserFullName { get; set; }
        public string? UserEmail { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
