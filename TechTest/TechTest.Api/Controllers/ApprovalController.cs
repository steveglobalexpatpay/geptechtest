using Microsoft.AspNetCore.Mvc;
using TechTest.Api.Application.Payments.ApprovePayment;
using TechTest.Api.Application.Payments.ApprovePayment.Models;
using TechTest.Api.Application.Payments.CommitPayment;
using TechTest.Api.Application.Payments.CommitPayment.Models;

namespace TechTest.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApprovalController : ControllerBase
    {
        private readonly ApprovePaymentHandler _approveHandler;
        private readonly CommitPaymentHandler _commitHandler;

        public ApprovalController(ApprovePaymentHandler approveHandler, CommitPaymentHandler commitHandler)
        {
            _approveHandler = approveHandler;
            _commitHandler = commitHandler;
        }

        [HttpPost("/approval/{paymentId}/approve")]
        public async Task<ActionResult> ApprovePayment(Guid paymentId, [FromBody] ApprovalRequest request)
        {
            ApprovePaymentResponseDto response = await _approveHandler.Handle(paymentId, request, HttpContext.RequestAborted);
            return Ok(response);
        }

        [HttpPost("/approval/{paymentId}/commit")]
        public async Task<ActionResult> CommitPayment(Guid paymentId, [FromBody] ApprovalRequest request)
        {
            CommitPaymentResponseDto response = await _commitHandler.Handle(paymentId, request, HttpContext.RequestAborted);
            return Ok(response);
        }
    }
}