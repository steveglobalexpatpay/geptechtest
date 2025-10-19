using TechTest.Api.Domain.Entities;
using TechTest.Api.Domain.Enums;
using TechTest.Api.Application.Payments.ApprovePayment.Models;
using TechTest.Api.Application.Payments.CommitPayment.Models;
using TechTest.Api.Application.Services.Abstractions;

namespace TechTest.Api.Application.Payments.CommitPayment
{
    public sealed class CommitPaymentHandler
    {
        private readonly IPaymentService _paymentService;
        private readonly IAssignmentService _assignmentService;
        private readonly IFxService _fxService;
        private readonly IPayrollService _payrollService;

        public CommitPaymentHandler(IPaymentService paymentService, IAssignmentService assignmentService, IFxService fxService, IPayrollService payrollService)
        {
            _paymentService = paymentService;
            _assignmentService = assignmentService;
            _fxService = fxService;
            _payrollService = payrollService;
        }

        public async Task<CommitPaymentResponseDto> Handle(Guid paymentId, ApprovalRequest request, CancellationToken cancellationToken)
        {
            Payment? payment = await _paymentService.GetByIdAsync(paymentId);
            if (payment == null)
            {
                throw new KeyNotFoundException("Payment not found");
            }

            // Enforce valid state transition: only Approved can be Committed
            if (payment.Status != PaymentStatus.Approved)
            {
                throw new InvalidOperationException("Only approved payments can be committed");
            }

            Assignment? assignment = await _assignmentService.GetAssignmentByIdAsync(payment.AssignmentId);
            if (assignment == null)
            {
                throw new KeyNotFoundException("Assignment not found");
            }

            decimal shadowRate;
            decimal payingRate;
            decimal shadowAmount;

            // If the payment currency is the same as the assignment currency, no conversion is needed
            if (string.Equals(payment.Currency, assignment.Currency, StringComparison.OrdinalIgnoreCase))
            {
                shadowRate = 1.0m;
                payingRate = 1.0m;
                shadowAmount = payment.SourceAmount;
            }
            // If the payment currency differs, convert payment currency -> assignment currency using FX
            else
            {
                decimal exchangeRate = await _fxService.GetExchangeRateAsync(payment.Currency, assignment.Currency, payment.PaymentDate);
                shadowRate = exchangeRate;
                payingRate = 1.0m;
                shadowAmount = Math.Round(payment.SourceAmount * exchangeRate, 2);
            }

            Payroll payroll = new Payroll
            {
                Id = Guid.NewGuid(),
                AssignmentId = payment.AssignmentId,
                PaymentAmount = payment.SourceAmount,
                ShadowAmount = shadowAmount,
                ShadowCurrencyRate = shadowRate,
                PayingCurrencyRate = payingRate,
                PayingCountry = assignment.HostCountry,
                ShadowCountry = assignment.HomeCountry,
                Currency = assignment.Currency,
                CreatedAt = DateTime.UtcNow,
                Status = PayrollStatus.Created
            };

            await _payrollService.AddAsync(payroll);
            
            payment.Status = PaymentStatus.Committed;
            await _paymentService.UpdateAsync(payment);

            return new CommitPaymentResponseDto
            {
                Id = payroll.Id,
                AssignmentId = payroll.AssignmentId,
                Status = payroll.Status
            };
        }
    }
}