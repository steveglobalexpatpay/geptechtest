using TechTest.Api.Domain.Enums;

namespace TechTest.Api.Application.Payments.CommitPayment.Models
{
    public sealed class CommitPaymentResponseDto
    {
        public Guid Id { get; init; }
        public string AssignmentId { get; init; } = string.Empty;
        public PayrollStatus Status { get; init; }
    }
}