using Poktco.Core.Models.Identity;

namespace Poktco.Core.Models.Entites
{
    public class Favorite
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
       
        public string? UserId { get; set; }
        public AppUser? User { get; set; }
      
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
    }

}