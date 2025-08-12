using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealTimeTasks.Data;
using RealTimeTasks.Web.Models;
using System.Security.Claims;

namespace RealTimeTasks.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly string _connectionString;

        public AccountController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
        }

        [HttpPost("signup")]
        public void Signup(SignupViewModel signup)
        {
            var repo = new UserRepository(_connectionString);
            repo.SignupUser(signup, signup.Password);

        }

        [HttpPost("login")]
        public User Login(LoginViewModel login)
        {
            var repo = new UserRepository(_connectionString);
            var user = repo.Login(login.Email, login.Password);
            if (user == null)
            {
                return null;
            }

            var claims = new List<Claim>
            {
                new Claim("user", login.Email)
            };
            HttpContext.SignInAsync(new ClaimsPrincipal(
                new ClaimsIdentity(claims, "Cookies", "user", "role"))).Wait();
            return user;

        }

        [HttpGet("getcurrentuser")]
        public User GetCurrentUser()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return null;
            }
            var email = User.Identity.Name;
            var repo = new UserRepository(_connectionString);
            return repo.GetByEmail(email);

        }

        [HttpGet("logout")]
        public void Logout()
        {
            HttpContext.SignOutAsync().Wait();
        }
    }
}
