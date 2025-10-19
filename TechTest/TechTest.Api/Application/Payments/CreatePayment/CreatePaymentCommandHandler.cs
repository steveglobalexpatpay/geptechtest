using TechTest.Api.Domain.Entities;
using TechTest.Api.Domain.Enums;
using TechTest.Api.Application.Payments.CreatePayment.Models;
using TechTest.Api.Application.Services.Abstractions;

namespace TechTest.Api.Application.Payments.CreatePayment
{
    public sealed class CreatePaymentCommandHandler
    {
        private readonly IAssignmentService _assignmentService;
        private readonly IFxService _fxService;
        private readonly IPaymentService _paymentService;

        public CreatePaymentCommandHandler(IAssignmentService assignmentService, IFxService fxService, IPaymentService paymentService)
        {
            _assignmentService = assignmentService;
            _fxService = fxService;
            _paymentService = paymentService;
        }

        public async Task<PaymentResponseDto> Handle(PaymentRequest request, CancellationToken cancellationToken)
        {
            // Validate assignment
            Assignment? assignment = await _assignmentService.GetAssignmentByIdAsync(request.AssignmentId);
            if (assignment == null)
            {
                throw new KeyNotFoundException("Assignment not found");
            }
            if (assignment.Status != AssignmentStatus.Active)
            {
                throw new InvalidOperationException("Assignment is not active");
            }

            // Validate amount
            if (request.Amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(request.Amount), "Amount must be greater than zero");
            }

            // Validate currency (use FX rate lookup as check to see if the currency is supported)
            try
            {
                _ = await _fxService.GetExchangeRateAsync(request.Currency, request.Currency, request.PaymentDate);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException("Unsupported currency", ex);
            }

            Payment payment = new Payment
            {
                Id = Guid.NewGuid(),
                AssignmentId = request.AssignmentId,
                SourceAmount = request.Amount,
                Currency = request.Currency,
                PaymentLocation = request.PaymentLocation,
                PaymentDate = request.PaymentDate,
                CreatedAt = DateTime.UtcNow,
                Status = PaymentStatus.PendingApproval
            };

            await _paymentService.AddAsync(payment);

            return new PaymentResponseDto
            {
                Id = payment.Id,
                AssignmentId = payment.AssignmentId,
                Amount = payment.SourceAmount,
                Currency = payment.Currency,
                PaymentLocation = payment.PaymentLocation,
                PaymentDate = payment.PaymentDate,
                CreatedAt = payment.CreatedAt,
                Status = payment.Status
            };
        }
    }
}