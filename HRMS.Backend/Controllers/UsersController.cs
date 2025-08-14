using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Backend.Controllers
{
    [Authorize]  // Protects all actions in this controller
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            // This endpoint requires a valid JWT token
            return Ok(new { message = "You are authenticated and can access this data." });
        }
    }
}
