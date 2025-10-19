using TechTest.Api.Domain.Enums;

namespace TechTest.Api.Application.Payments.ApprovePayment.Models
{
    public sealed class ApprovePaymentResponseDto
    {
        public Guid Id { get; init; }
        public PaymentStatus Status { get; init; }
        public string? Comment { get; init; }
    }
}