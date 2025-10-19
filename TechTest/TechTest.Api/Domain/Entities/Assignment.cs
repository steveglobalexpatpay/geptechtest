using TechTest.Api.Domain.Enums;

namespace TechTest.Api.Domain.Entities
{
    public class Assignment
    {
        public string AssignmentId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string HomeCountry { get; set; } = string.Empty;
        public string HostCountry { get; set; } = string.Empty;
        public string HostCity { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        // Approval workflow properties
        public AssignmentStatus Status { get; set; } = AssignmentStatus.Active;
    }
}