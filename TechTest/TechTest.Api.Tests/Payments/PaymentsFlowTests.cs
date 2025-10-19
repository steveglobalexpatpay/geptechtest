using Xunit;
using TechTest.Api.Application.Payments.ApprovePayment;
using TechTest.Api.Application.Payments.ApprovePayment.Models;
using TechTest.Api.Application.Payments.CommitPayment;
using TechTest.Api.Application.Payments.CreatePayment;
using TechTest.Api.Application.Payments.CreatePayment.Models;
using TechTest.Api.Application.Services;
using TechTest.Api.Application.Services.Abstractions;
using TechTest.Api.Domain.Enums;
using TechTest.Api.Application.Payments.CommitPayment.Models;

namespace TechTest.Api.Tests.Payments
{
    public class PaymentsFlowTests
    {
        private readonly IAssignmentService _assignmentService;
        private readonly IFxService _fxService;
        private readonly IPaymentService _paymentService;
        private readonly IPayrollService _payrollService;

        public PaymentsFlowTests()
        {
            _assignmentService = new AssignmentService();
            _fxService = new FxService();
            _paymentService = new PaymentService();
            _payrollService = new PayrollService();
        }

        [Fact]
        public async Task CreatePayment_SetsPendingApproval()
        {
            CreatePaymentCommandHandler handler = new CreatePaymentCommandHandler(_assignmentService, _fxService, _paymentService);
            PaymentRequest request = new PaymentRequest
            {
                AssignmentId = "ASG-2024-001",
                Amount = 1000m,
                Currency = "USD",
                PaymentLocation = "London",
                PaymentDate = DateTime.UtcNow
            };

            PaymentResponseDto response = await handler.Handle(request, CancellationToken.None);

            Assert.Equal(PaymentStatus.PendingApproval, response.Status);
            Assert.True(response.Id != Guid.Empty);
        }

        [Fact]
        public async Task ApprovePayment_TransitionsToApproved()
        {
            // Arrange: create pending payment
            CreatePaymentCommandHandler createHandler = new CreatePaymentCommandHandler(_assignmentService, _fxService, _paymentService);
            PaymentRequest paymentRequest = new PaymentRequest
            {
                AssignmentId = "ASG-2024-001",
                Amount = 500m,
                Currency = "USD",
                PaymentLocation = "London",
                PaymentDate = DateTime.UtcNow
            };
            PaymentResponseDto created = await createHandler.Handle(paymentRequest, CancellationToken.None);

            ApprovePaymentHandler approveHandler = new ApprovePaymentHandler(_paymentService);
            ApprovalRequest approval = new ApprovalRequest { Approve = true, Comment = "ok" };

            ApprovePaymentResponseDto approved = await approveHandler.Handle(created.Id, approval, CancellationToken.None);

            Assert.Equal(PaymentStatus.Approved, approved.Status);
        }

        [Fact]
        public async Task RejectPayment_TransitionsToRejected()
        {
            CreatePaymentCommandHandler createHandler = new CreatePaymentCommandHandler(_assignmentService, _fxService, _paymentService);
            PaymentRequest paymentRequest = new PaymentRequest
            {
                AssignmentId = "ASG-2024-001",
                Amount = 500m,
                Currency = "USD",
                PaymentLocation = "London",
                PaymentDate = DateTime.UtcNow
            };
            PaymentResponseDto created = await createHandler.Handle(paymentRequest, CancellationToken.None);

            ApprovePaymentHandler approveHandler = new ApprovePaymentHandler(_paymentService);
            ApprovalRequest approval = new ApprovalRequest { Approve = false, Comment = "no" };

            ApprovePaymentResponseDto rejected = await approveHandler.Handle(created.Id, approval, CancellationToken.None);

            Assert.Equal(PaymentStatus.Rejected, rejected.Status);
        }

        [Fact]
        public async Task CommitPayment_CreatesPayrollAndMarksCommitted()
        {
            // Create and approve first
            CreatePaymentCommandHandler createHandler = new CreatePaymentCommandHandler(_assignmentService, _fxService, _paymentService);
            PaymentRequest paymentRequest = new PaymentRequest
            {
                AssignmentId = "ASG-2024-001",
                Amount = 500m,
                Currency = "USD",
                PaymentLocation = "London",
                PaymentDate = DateTime.UtcNow
            };
            PaymentResponseDto created = await createHandler.Handle(paymentRequest, CancellationToken.None);

            ApprovePaymentHandler approveHandler = new ApprovePaymentHandler(_paymentService);
            await approveHandler.Handle(created.Id, new ApprovalRequest { Approve = true }, CancellationToken.None);

            CommitPaymentHandler commitHandler = new CommitPaymentHandler(_paymentService, _assignmentService, _fxService, _payrollService);
            CommitPaymentResponseDto committed = await commitHandler.Handle(created.Id, new ApprovalRequest { Comment = "post" }, CancellationToken.None);

            Assert.Equal(Domain.Enums.PayrollStatus.Created, committed.Status);
        }
    }
}


