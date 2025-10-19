using System.Text.Json.Serialization;
using TechTest.Api.Application.Payments.ApprovePayment;
using TechTest.Api.Application.Payments.CommitPayment;
using TechTest.Api.Application.Payments.CreatePayment;
using TechTest.Api.Application.Services.Abstractions;
using TechTest.Api.Application.Services;

namespace TechTest.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
            
            // Dependency Injection registrations
            builder.Services.AddSingleton<IAssignmentService, AssignmentService>();
            builder.Services.AddSingleton<IFxService, FxService>();
            builder.Services.AddSingleton<IPaymentService, PaymentService>();
            builder.Services.AddSingleton<IPayrollService, PayrollService>();

            builder.Services.AddScoped<CreatePaymentCommandHandler>();
            builder.Services.AddScoped<ApprovePaymentHandler>();
            builder.Services.AddScoped<CommitPaymentHandler>();
          
            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
