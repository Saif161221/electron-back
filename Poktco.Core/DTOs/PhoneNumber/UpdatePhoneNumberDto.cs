using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.PhoneNumber
{
    public class UpdatePhoneNumberDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
    }
}
