using Poktco.Core.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Entites
{
    public class PhoneNumber : BaseEntity
    {
        public string CountryCode { get; set; } = "+966"; // Saudi Arabia default
        public string Number { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;

        // Navigation
        public string? UserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
