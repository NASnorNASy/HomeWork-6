//using Microsoft.AspNetCore.Mvc;
//using PASSWORD.DTOs;
//using PASSWORD.Services.Interfaces;

//namespace PASSWORD.Controllers
//{
//    public class AuthController : Controller
//    {
//        readonly IAuthService _authService;
//        public AuthController(IAuthService authService)
//        {
//            _authService = authService;
//        }

//        [HttpGet]
//        public IActionResult Register()
//        {
//            return View();
//        }

//        [HttpPost]
//        public IActionResult Register(RegistrDto obj)
//        {
//            if(!ModelState.IsValid)
//            {
//                return View(obj);
//            }

//            _authService.Register(obj);
//            return RedirectToAction("Users");
//        }

//        [HttpGet]
//        public IActionResult Users()
//        {
//            var users = _authService.getallUser();
//            return View(users);
//        }
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PASSWORD.DTOs;
using PASSWORD.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PASSWORD.Controllers
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.login != "hello@gmail.com" && request.password != "hello")
            {
                return Unauthorized("Wrong login or password");
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, request.login),
                new Claim(ClaimTypes.Role, "Admin")
            };
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));

            var datajwt = new SigningCredentials(secretKey,SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:issuer"],
                audience: _configuration["Jwt:audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: datajwt
                );

            var finaltoken = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { 
            token = finaltoken
            });

        }

        [HttpGet("public")]
        public IActionResult Index()
        {
            return Ok(new
            {
                msg = "You have public access"
            });
        }

        [Authorize]
        [HttpGet("private")]
        public IActionResult Index1()
        {
            return Ok(new
            {
                msg = "You have private access",
                user = User.Identity.Name
            });
        }
    }
}
