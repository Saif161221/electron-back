using Poktco.Core.Enums;
using Poktco.Core.Models.Identity;

namespace Poktco.Core.Models.Entites
{
    public class Review
    {
        public int Id { get; set; }
        public ProductRating Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
      
        public int ProductId { get; set; }
        public Product Product { get; set; }
       
        public string UserId { get; set; }
        public AppUser User { get; set; }
    }

}