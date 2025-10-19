using TechTest.Api.Domain.Entities;
using TechTest.Api.Domain.Enums;
using TechTest.Api.Application.Services.Abstractions;

namespace TechTest.Api.Application.Services
{
    public sealed class AssignmentService : IAssignmentService
    {
        private readonly List<Assignment> _assignments;

        public AssignmentService()
        {
            _assignments = new List<Assignment>
            {
                new Assignment
                {
                    AssignmentId = "ASG-2024-001",
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    StartDate = DateTime.Now.AddDays(30),
                    EndDate = DateTime.Now.AddDays(120),
                    HomeCountry = "US",
                    HostCountry = "UK",
                    HostCity = "London",
                    Currency = "USD",
                    Status = AssignmentStatus.Active
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-002",
                    FirstName = "Michael",
                    LastName = "Chen",
                    StartDate = DateTime.Now.AddDays(45),
                    EndDate = DateTime.Now.AddDays(730),
                    HomeCountry = "US",
                    HostCountry = "SG",
                    HostCity = "Singapore",
                    Currency = "USD",
                    Status = AssignmentStatus.Active
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-003",
                    FirstName = "Emma",
                    LastName = "Rodriguez",
                    StartDate = DateTime.Now.AddDays(60),
                    EndDate = DateTime.Now.AddDays(545),
                    HomeCountry = "UK",
                    HostCountry = "DE",
                    HostCity = "Frankfurt",
                    Currency = "EUR",
                    Status = AssignmentStatus.Active
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-004",
                    FirstName = "David",
                    LastName = "Williams",
                    StartDate = DateTime.Now.AddDays(15),
                    EndDate = DateTime.Now.AddDays(1095),
                    HomeCountry = "CA",
                    HostCountry = "JP",
                    HostCity = "Tokyo",
                    Currency = "USD",
                    Status = AssignmentStatus.Active
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-005",
                    FirstName = "Lisa",
                    LastName = "Anderson",
                    StartDate = DateTime.Now.AddDays(7),
                    EndDate = DateTime.Now.AddDays(97),
                    HomeCountry = "US",
                    HostCountry = "AU",
                    HostCity = "Sydney",
                    Currency = "AUD",
                    Status = AssignmentStatus.Active
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-006",
                    FirstName = "James",
                    LastName = "Taylor",
                    StartDate = DateTime.Now.AddDays(90),
                    EndDate = DateTime.Now.AddDays(455),
                    HomeCountry = "AU",
                    HostCountry = "US",
                    HostCity = "New York",
                    Currency = "USD",
                    Status = AssignmentStatus.Inactive
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-007",
                    FirstName = "Maria",
                    LastName = "Garcia",
                    StartDate = DateTime.Now.AddDays(120),
                    EndDate = DateTime.Now.AddDays(485),
                    HomeCountry = "ES",
                    HostCountry = "MX",
                    HostCity = "Mexico City",
                    Currency = "USD",
                    Status = AssignmentStatus.Inactive
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-008",
                    FirstName = "Robert",
                    LastName = "Kim",
                    StartDate = DateTime.Now.AddDays(180),
                    EndDate = null,
                    HomeCountry = "KR",
                    HostCountry = "US",
                    HostCity = "San Francisco",
                    Currency = "USD",
                    Status = AssignmentStatus.Active
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-009",
                    FirstName = "Anna",
                    LastName = "Miller",
                    StartDate = DateTime.Now.AddDays(60),
                    EndDate = DateTime.Now.AddDays(425),
                    HomeCountry = "DE",
                    HostCountry = "CN",
                    HostCity = "Shanghai",
                    Currency = "USD",
                    Status = AssignmentStatus.Active
                },
                new Assignment
                {
                    AssignmentId = "ASG-2024-010",
                    FirstName = "Alex",
                    LastName = "Thompson",
                    StartDate = DateTime.Now.AddDays(14),
                    EndDate = DateTime.Now.AddDays(379),
                    HomeCountry = "UK",
                    HostCountry = "IN",
                    HostCity = "Bangalore",
                    Currency = "USD",
                    Status = AssignmentStatus.Active
                }
            };
        }

        public Task<IEnumerable<Assignment>> GetAllAssignmentsAsync()
        {
            return Task.FromResult(_assignments.AsEnumerable());
        }

        public Task<Assignment?> GetAssignmentByIdAsync(string assignmentId)
        {
            Assignment? assignment = _assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
            return Task.FromResult(assignment);
        }
    }
}