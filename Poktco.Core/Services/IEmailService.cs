using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services
{
    public interface IEmailService
    {
        Task SendOrderConfirmationAsync(AppUser user, Order order, byte[] pdfBytes);
    }

}
