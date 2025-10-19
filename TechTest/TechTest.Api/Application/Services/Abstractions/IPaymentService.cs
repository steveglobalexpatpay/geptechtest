using TechTest.Api.Domain.Entities;

namespace TechTest.Api.Application.Services.Abstractions
{
    public interface IPaymentService
    {
        Task AddAsync(Payment payment);
        Task<Payment?> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(Payment payment);
        Task<IReadOnlyCollection<Payment>> ListAsync();
    }
}