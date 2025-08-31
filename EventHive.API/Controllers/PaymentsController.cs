using EventHive.API.DTOs;
using EventHive.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHive.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentService _paymentService;

        public PaymentsController(PaymentService paymentService) => _paymentService = paymentService;

        // Simple payment endpoint - no Stripe/PayPal integration as requested
        [Authorize]
        [HttpPost("pay")]
        public async Task<IActionResult> Pay([FromBody] PaymentDto dto)
        {
            // In real app: validate ticket belongs to user, amount correctness, etc.
            var payment = await _paymentService.RecordPaymentAsync(dto.TicketId, dto.Amount, dto.PaymentReference);
            return Ok(payment);
        }
    }
}
