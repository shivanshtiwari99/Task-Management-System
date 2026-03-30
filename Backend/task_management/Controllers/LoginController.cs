using Application_Layer.DTOs;
using Application_Layer.Interface;
using Application_Layer.Sevices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace task_management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        private readonly JwtService _jwt;

        public AuthController(IAuthService service,JwtService jwt)
        {
            _service = service;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDTO login)
        {
            var user = _service.Login(login);

            if (user == null)
            {
                return Unauthorized("Invalid Email or Password");
            }

            var token = _jwt.GenerateToken(user);

            return Ok(new
            {
                Token = token,
                Role = user.Role,
                Emp_Id = user.Emp_Id,
                Email=user.Email
            });
        }
    }
}
