namespace TechTest.Api.Models.Entities
{
    public class Assignment
    {
        public string AssignmentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string HomeCountry { get; set; }
        public string HostCountry { get; set; }
        public string HostCity { get; set; }
        public string Currency { get; set; }

        // Approval workflow properties
        public string Status { get; set; } = "Active";

    }
}
