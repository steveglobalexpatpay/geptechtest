using System.Collections.Concurrent;
using TechTest.Api.Domain.Entities;
using TechTest.Api.Application.Services.Abstractions;

namespace TechTest.Api.Application.Services
{
    public sealed class PayrollService : IPayrollService
    {
        private readonly ConcurrentDictionary<Guid, Payroll> _payrolls = new ConcurrentDictionary<Guid, Payroll>();

        public Task AddAsync(Payroll payroll)
        {
            _payrolls[payroll.Id] = payroll;
            return Task.CompletedTask;
        }

        public Task<Payroll?> GetByIdAsync(Guid id)
        {
            _payrolls.TryGetValue(id, out Payroll? payroll);
            return Task.FromResult(payroll);
        }

        public Task<IReadOnlyCollection<Payroll>> ListAsync()
        {
            IReadOnlyCollection<Payroll> snapshot = _payrolls.Values.ToList();
            return Task.FromResult(snapshot);
        }
    }
}