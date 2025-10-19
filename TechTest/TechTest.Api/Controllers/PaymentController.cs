using Microsoft.AspNetCore.Mvc;
using TechTest.Api.Application.Payments.CreatePayment;
using TechTest.Api.Application.Payments.CreatePayment.Models;

namespace TechTest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly CreatePaymentCommandHandler _createPaymentHandler;

        public PaymentController(CreatePaymentCommandHandler createPaymentHandler)
        {
            _createPaymentHandler = createPaymentHandler;
        }

        [HttpPost]
        public async Task<ActionResult> CreatePayment([FromBody] PaymentRequest request)
        {
            PaymentResponseDto response = await _createPaymentHandler.Handle(request, HttpContext.RequestAborted);
            return Ok(response);

        }
    }
}