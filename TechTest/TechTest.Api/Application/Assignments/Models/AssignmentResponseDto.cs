namespace TechTest.Api.Application.Assignments.Models
{
    public sealed class AssignmentResponseDto
    {
        public string AssignmentId { get; init; } = string.Empty;
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public DateTime StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public string HomeCountry { get; init; } = string.Empty;
        public string HostCountry { get; init; } = string.Empty;
        public string HostCity { get; init; } = string.Empty;
        public string Currency { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
    }
}


