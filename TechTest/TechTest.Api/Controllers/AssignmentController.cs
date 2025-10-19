using Microsoft.AspNetCore.Mvc;
using TechTest.Api.Application.Assignments.Models;
using TechTest.Api.Application.Services.Abstractions;
using TechTest.Api.Domain.Entities;

namespace TechTest.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        public AssignmentController(IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }


        [HttpGet]
        public async Task<ActionResult> Get()
        {
            IEnumerable<Assignment> assignments = await _assignmentService.GetAllAssignmentsAsync();
            IEnumerable<AssignmentResponseDto> response = assignments.Select(a => new AssignmentResponseDto
            {
                AssignmentId = a.AssignmentId,
                FirstName = a.FirstName,
                LastName = a.LastName,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                HomeCountry = a.HomeCountry,
                HostCountry = a.HostCountry,
                HostCity = a.HostCity,
                Currency = a.Currency,
                Status = a.Status.ToString()
            });
            return Ok(response);
        }
    }
}