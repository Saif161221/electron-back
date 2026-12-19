using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.PhoneNumber
{
    public class PhoneNumberDto
    {
        public int Id { get; set; }
        public string? Number { get; set; }
        public bool IsPrimary { get; set; }
    }
}
