using TechTest.Api.Domain.Entities;

namespace TechTest.Api.Application.Services.Abstractions
{
    public interface IPayrollService
    {
        Task AddAsync(Payroll payroll);
        Task<Payroll?> GetByIdAsync(Guid id);
        Task<IReadOnlyCollection<Payroll>> ListAsync();
    }
}


