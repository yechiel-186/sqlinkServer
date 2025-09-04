using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace sqllinkServer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IConfiguration _configuration;
        //public static Users user = new Users();

        public ProjectsController(AppDbContext dbContext, IConfiguration configuration )

        {
            _configuration = configuration;
            _dbContext = dbContext;
        }

        [HttpGet("GetProjects")]
        public ActionResult<Projects[]> GetProjects()
        {
            var jwt = Request.Headers["Authorization"].FirstOrDefault();
            if (jwt != null)
            {
                var token = jwt.Substring("Bearer ".Length).Trim();
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token);
                Console.WriteLine(jwtToken.ToString());
                var userName = jwtToken?.Claims?.FirstOrDefault()?.Value;
                var projects = _dbContext.Projects.Where(u => u.User.Name == userName).ToList();
                if (projects != null)
                {
                    return Ok(projects);
                }
            }
            return NotFound(new { message = "User not found" });
        }

    }
}
