namespace TechTest.Api.Models.Entities
{
    public class Payroll
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal ShadowAmount { get; set; }
        public decimal ShadowCurrencyRate { get; set; }
        public decimal PayingCurrencyRate { get; set; }
        public string PayingCountry { get; set; }
        public string ShadowCountry { get; set; }
        public string Currency { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
    }
}
