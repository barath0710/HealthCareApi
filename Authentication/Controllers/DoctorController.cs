using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareAPI.Controllers
{
    [Authorize(Roles = "Doctor")]
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        [HttpGet("dashboard")]
        public IActionResult Get()
        {
            return Ok("Doctor Access Granted");
        }
    }
}