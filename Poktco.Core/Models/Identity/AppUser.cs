using Microsoft.AspNetCore.Identity;
using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Identity
{
    public class AppUser : IdentityUser
    {
        public UserRole UserRole { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        // Navigation Properties 
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<PhoneNumber> PhoneNumbers { get; set; } = new List<PhoneNumber>(); 
        public ICollection<UserCoupon> UserCoupons { get; set; } = new List<UserCoupon>();
        public ICollection<Order>  Orders { get; set; } = new List<Order>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();       
        public ICollection<Review> Reviews { get; set; } = new List<Review>();


    }
}
