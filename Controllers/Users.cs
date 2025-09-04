using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace sqllinkServer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public UsersController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet(Name = "GetUsers")]
        public IEnumerable<string> Get()
        {
            return new string[] { "user1", "user2" };
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _dbContext.Users
                .FirstOrDefault(u => u.Email == request.Email && u.Password == request.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtKey = "your_secret_key_here_hgftghf_jhghjjjh;lk";
            var key = Encoding.ASCII.GetBytes(jwtKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, user.Name) }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new[] {
            new {
            personalDetails =
                new {
                 name = user.Name,
                 Team = user.Team,
                 joinedAt = user.joinedAt,
                 avatar = user.avatar
            },
                token = tokenString }
            });
        }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UsersSeed
    {
        private readonly AppDbContext _dbContext;

        public UsersSeed(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Seed ()
        {
           if (_dbContext.Users.ToList().Count() == 0)
            {

            _dbContext.Users.Add(new Users
            {
                Name = "InitialUser",
                Email = "initialuser@example.com",
                Team = "Developers",
                joinedAt = "2020-01-01",
                avatar = "https://avatarfiles.alphacoders.com/164/thumb-164632.jpg",
                Password = "Initial123",
            });

            _dbContext.Users.AddRange(
                new Users
                {
                    Name = "Admin",
                    Email = "admin@example.com",
                    Team = "Admins",
                    joinedAt = "2018-10-01",
                    avatar = "https://avatarfiles.alphacoders.com/164/thumb-164632.jpg",
                    Password = "As123456"
                },
                new Users
                {
                    Name = "User1",
                    Email = "user1@example.com",
                    Team = "Developers",
                    joinedAt = "2019-05-15",
                    avatar = "https://avatarfiles.alphacoders.com/164/thumb-164632.jpg",
                    Password = "User1234"
                }
            );
            }
            _dbContext.SaveChanges();
            var user = _dbContext.Users.FirstOrDefault();
            if(_dbContext.Projects.ToList().Count == 0)
            {
                _dbContext.Projects.AddRange(
                       new Projects { Name = "Backend Project", Score = 88, DurationInDays = 35, BugsCount = 74, MadeDadeline = false, User = user },
                       new Projects { Name = "Design Project", Score = 68, DurationInDays = 55, BugsCount = 52, MadeDadeline = false, User = user },
                       new Projects { Name = "Backend Project", Score = 90, DurationInDays = 36, BugsCount = 34, MadeDadeline = true, User = user },
                       new Projects { Name = "Frontend Project", Score = 99, DurationInDays = 51, BugsCount = 32, MadeDadeline = true, User = user },
                       new Projects { Name = "Design Project", Score = 97, DurationInDays = 68, BugsCount = 42, MadeDadeline = true, User = user },
                       new Projects { Name = "Backend Project", Score = 97, DurationInDays = 66, BugsCount = 64, MadeDadeline = false, User = user },
                       new Projects { Name = "Fullstack Project", Score = 79, DurationInDays = 61, BugsCount = 63, MadeDadeline = true, User = user },
                       new Projects { Name = "Backend Project", Score = 66, DurationInDays = 62, BugsCount = 50, MadeDadeline = true, User = user },
                       new Projects { Name = "Design Project", Score = 95, DurationInDays = 59, BugsCount = 65, MadeDadeline = false, User = user },
                       new Projects { Name = "Backend Project", Score = 79, DurationInDays = 44, BugsCount = 72, MadeDadeline = false, User = user },
                       new Projects { Name = "Backend Project", Score = 93, DurationInDays = 66, BugsCount = 72, MadeDadeline = true, User = user },
                       new Projects { Name = "Design Project", Score = 100, DurationInDays = 39, BugsCount = 47, MadeDadeline = true, User = user },
                       new Projects { Name = "Design Project", Score = 87, DurationInDays = 68, BugsCount = 56, MadeDadeline = false, User = user },
                       new Projects { Name = "Fullstack Project", Score = 76, DurationInDays = 36, BugsCount = 73, MadeDadeline = true, User = user },
                       new Projects { Name = "Frontend Project", Score = 91, DurationInDays = 37, BugsCount = 38, MadeDadeline = true, User = user },
                       new Projects { Name = "Backend Project", Score = 84, DurationInDays = 37, BugsCount = 57, MadeDadeline = false, User = user }
                       ); 
            _dbContext.SaveChanges();
            }
        }
    }
}
