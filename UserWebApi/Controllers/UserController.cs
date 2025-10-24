using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserLibrary.Repos;

namespace UserWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        IUserRepository userRepo;
        public UserController(IUserRepository repo)
        {
            userRepo = repo;
        }

        [HttpPost("{userId}/{password}")]
        public async Task<IActionResult> Register(string userId, string password)
        {
            try
            {
                await userRepo.Register(userId, password);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{userId}/{password}")]
        public async Task<IActionResult> Login(string userId, string password)
        {
            try
            {
                var userRole = await userRepo.Login(userId, password);
                return Ok(userRole);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
