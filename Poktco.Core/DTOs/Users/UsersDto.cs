using Poktco.Core.Models.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Users
{
    public class UsersDto : UserInfoDto
    {
        public string Id { get; set; } = null!; 
        public string? UserRole { get; set; }

    }
}
