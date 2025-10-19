using TechTest.Api.Domain.Entities;
using TechTest.Api.Domain.Enums;
using TechTest.Api.Application.Payments.ApprovePayment.Models;
using TechTest.Api.Application.Services.Abstractions;

namespace TechTest.Api.Application.Payments.ApprovePayment
{
    public sealed class ApprovePaymentHandler
    {
        private readonly IPaymentService _paymentService;

        public ApprovePaymentHandler(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public async Task<ApprovePaymentResponseDto> Handle(Guid paymentId, ApprovalRequest request, CancellationToken cancellationToken)
        {
            Payment? payment = await _paymentService.GetByIdAsync(paymentId);
            if (payment == null)
            {
                throw new KeyNotFoundException("Payment not found");
            }

            // Enforce valid state transition: only PendingApproval can move to Approved/Rejected
            if (payment.Status != PaymentStatus.PendingApproval)
            {
                throw new InvalidOperationException("Only pending payments can be approved or rejected");
            }

            if (request.Approve)
            {
                payment.Status = PaymentStatus.Approved;
            }
            else
            {
                payment.Status = PaymentStatus.Rejected;
            }

            payment.ApprovalComment = request.Comment;

            await _paymentService.UpdateAsync(payment);

            return new ApprovePaymentResponseDto
            {
                Id = payment.Id,
                Status = payment.Status,
                Comment = payment.ApprovalComment
            };
        }
    }
}