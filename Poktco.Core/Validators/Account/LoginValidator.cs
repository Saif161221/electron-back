using FluentValidation;
using Poktco.Core.Models.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Validators.Account
{
    public class LoginValidator : AbstractValidator<LoginRequest>
    {
        public LoginValidator()
        {
            //RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.EmailOrPhone).NotEmpty();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}
