using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using Poktco.Core.Helpers;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    // [Authorize(Roles = "Admin")]
    public class AdminOrderController : ApiBaseController
    {
        private readonly IAdminOrderService _adminOrderService;

        public AdminOrderController(IAdminOrderService adminOrderService)
        {
            _adminOrderService = adminOrderService;
        }

        [HttpGet("GetAllOrders")]
        public async Task<IActionResult> GetAllOrders([FromQuery] OrderQueryOptions options)
        {
            var result = await _adminOrderService.GetAllOrdersAsync(options);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetOrderDetails/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            var result = await _adminOrderService.GetOrderDetailsByIdAsync(orderId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateOrderStatus")]
        public async Task<IActionResult> UpdateOrderStatus([FromBody] UpdateOrderStatusDto dto)
        {
            var result = await _adminOrderService.UpdateOrderStatusAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPatch("{orderId}/PaymentStatus")]
        public async Task<IActionResult> TogglePaymentStatus(int orderId)
        {
            var result = await _adminOrderService.UpdateOrderPaymentStatusAsync(orderId);
            return StatusCode(result.StatusCode, result);
        }


        [HttpGet("{orderId}/invoice")]
        public async Task<IActionResult> GetInvoice(int orderId)
        {
            var order = await _adminOrderService.GetOrderDetailsByIdAsync(orderId);
            if (order.StatusCode != 200 || order.Data == null)
                return NotFound(order.Message);

            var pdfResponse = OrderInvoiceHelper.GenerateOrderInvoicePdf(order.Data);
            if (pdfResponse.StatusCode != 200)
                return StatusCode(500, pdfResponse.Message);

            return File(pdfResponse.Data, "application/pdf", $"Invoice_{orderId}.pdf");
        }
    }
}
