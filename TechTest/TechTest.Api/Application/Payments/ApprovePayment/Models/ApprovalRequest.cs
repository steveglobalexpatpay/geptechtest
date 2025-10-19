namespace TechTest.Api.Application.Payments.ApprovePayment.Models
{
    public class ApprovalRequest
    {
        public bool Approve { get; set; }
        public string? Comment { get; set; }
    }
}