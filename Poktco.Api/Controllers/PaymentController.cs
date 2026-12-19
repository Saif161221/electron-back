using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Poktco.Core.DTOs.Payment;
using Poktco.Core.Enums;
using Poktco.Core.Services.Programe;
using System.Net.Http.Headers;

namespace Poktco.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IHyperPayService _hyperPayService;
        private readonly IConfiguration configuration;

        public PaymentController(IHyperPayService hyperPayService
            , IConfiguration configuration)
        {
            _hyperPayService = hyperPayService;
            this.configuration = configuration;
        }

   
        [HttpGet("status")]
        public async Task<IActionResult> GetPaymentStatus([FromQuery] string resourcePath)
        {
            var status = await _hyperPayService.GetPaymentStatusAsync(resourcePath);
            return Ok(status);
        }


    }
}
