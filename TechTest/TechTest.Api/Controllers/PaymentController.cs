using Microsoft.AspNetCore.Mvc;
using TechTest.Api.Models.Requests;

namespace TechTest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult> CreatePayment(Guid paymentId, [FromBody] PaymentRequest request)
        {
            throw new NotImplementedException();

        }
    }
}
