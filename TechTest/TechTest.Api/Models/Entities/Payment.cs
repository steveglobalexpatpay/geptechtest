namespace TechTest.Api.Models.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public decimal SourceAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string PaymentLocation { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
    }
}
