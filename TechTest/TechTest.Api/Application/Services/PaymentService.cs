using System.Collections.Concurrent;
using TechTest.Api.Domain.Entities;
using TechTest.Api.Application.Services.Abstractions;

namespace TechTest.Api.Application.Services
{
    public sealed class PaymentService : IPaymentService
    {
        private readonly ConcurrentDictionary<Guid, Payment> _payments = new ConcurrentDictionary<Guid, Payment>();

        public Task AddAsync(Payment payment)
        {
            _payments[payment.Id] = payment;
            return Task.CompletedTask;
        }

        public Task<Payment?> GetByIdAsync(Guid id)
        {
            _payments.TryGetValue(id, out Payment? payment);
            return Task.FromResult(payment);
        }

        public Task<bool> UpdateAsync(Payment payment)
        {
            _payments[payment.Id] = payment;
            return Task.FromResult(true);
        }

        public Task<IReadOnlyCollection<Payment>> ListAsync()
        {
            IReadOnlyCollection<Payment> snapshot = _payments.Values.ToList();
            return Task.FromResult(snapshot);
        }
    }
}