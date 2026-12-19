using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    //[Authorize]
    public class DeliveryMethodController : ApiBaseController
    {
        private readonly IDeliveryMethodService _deliveryMethodService;
        private readonly ILogger<DeliveryMethodController> _logger;

        public DeliveryMethodController(IDeliveryMethodService deliveryMethodService, ILogger<DeliveryMethodController> logger)
        {
            _deliveryMethodService = deliveryMethodService;
            _logger = logger;
        }

        [HttpGet("GetAllDeliveryMethods")]
        public async Task<IActionResult> GetAllDeliveryMethods()
        {
            var result = await _deliveryMethodService.GetAllAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetDeliveryMethodById/{id}")]
        public async Task<IActionResult> GetDeliveryMethodById(int id)
        {
            var result = await _deliveryMethodService.GetByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
