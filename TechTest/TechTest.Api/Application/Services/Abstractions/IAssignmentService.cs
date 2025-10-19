using TechTest.Api.Domain.Entities;

namespace TechTest.Api.Application.Services.Abstractions
{
    public interface IAssignmentService
    {
        Task<Assignment?> GetAssignmentByIdAsync(string assignmentId);
        Task<IEnumerable<Assignment>> GetAllAssignmentsAsync();
    }
}