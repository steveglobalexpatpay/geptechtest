using Microsoft.AspNetCore.Mvc;
using TechTest.Api.Models.Requests;

namespace TechTest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalController : ControllerBase
    {

        [HttpPost("/approval/{paymentId}/approve")]
        public async Task<ActionResult> ApprovePayment(Guid paymentId, [FromBody] ApprovalRequest request)
        {
            throw new NotImplementedException();
        }

        [HttpPost("/approval/{paymentId}/commit")]
        public async Task<ActionResult> CommitPayment(Guid paymentId, [FromBody] ApprovalRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
