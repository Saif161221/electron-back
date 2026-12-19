using Poktco.Core.DTOs.Address;
using Poktco.Core.DTOs.PhoneNumber;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Account
{
    public class UserInfoDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<PhoneNumberDto> PhoneNumbers { get; set; } = new();
        public List<AddressDto> Addresses { get; set; } = new();
    }
}
