using TechTest.Api.Domain.Enums;

namespace TechTest.Api.Application.Payments.CreatePayment
{
    public sealed class PaymentResponseDto
    {
        public Guid Id { get; init; }
        public string AssignmentId { get; init; } = string.Empty;
        public decimal Amount { get; init; }
        public string Currency { get; init; } = string.Empty;
        public string PaymentLocation { get; init; } = string.Empty;
        public DateTime PaymentDate { get; init; }
        public DateTime CreatedAt { get; init; }
        public PaymentStatus Status { get; init; }
    }
}