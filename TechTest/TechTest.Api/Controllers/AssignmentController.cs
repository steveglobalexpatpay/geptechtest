using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechTest.Api.Services;

namespace TechTest.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        public AssignmentController()
        {
            
        }


        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await MockAssignmentService.GetAllAssignmentsAsync());
        }
    }
}
