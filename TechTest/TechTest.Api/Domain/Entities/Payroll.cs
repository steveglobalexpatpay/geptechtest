using TechTest.Api.Domain.Enums;

namespace TechTest.Api.Domain.Entities
{
    public class Payroll
    {
        public Guid Id { get; set; }
        public string AssignmentId { get; set; } = string.Empty;
        public decimal PaymentAmount { get; set; }
        public decimal ShadowAmount { get; set; }
        public decimal ShadowCurrencyRate { get; set; }
        public decimal PayingCurrencyRate { get; set; }
        public string PayingCountry { get; set; } = string.Empty;
        public string ShadowCountry { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public PayrollStatus Status { get; set; }
    }
}