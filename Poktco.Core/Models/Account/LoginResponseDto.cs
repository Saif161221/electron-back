using Poktco.Core.DTOs.Address;
using Poktco.Core.DTOs.PhoneNumber;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Models.Account
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<PhoneNumberDto> PhoneNumbers { get; set; } = new();
        public List<AddressDto> Addresses { get; set; } = new();
    }
}
