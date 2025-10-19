using TechTest.Api.Domain.Enums;

namespace TechTest.Api.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }
        public string AssignmentId { get; set; } = string.Empty;
        public decimal SourceAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string PaymentLocation { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public PaymentStatus Status { get; set; }
        public string? ApprovalComment { get; set; }
    }
}