namespace TechTest.Api.Application.Payments.CreatePayment.Models
{
    public class PaymentRequest
    {
        public string AssignmentId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string PaymentLocation { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
    }
}