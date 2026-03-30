using Application_Layer.DTOs;
using Application_Layer.Sevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace task_management.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public IActionResult Register([FromForm]EmployeeRegDTO emp)
        {
            int result = _service.Register(emp);

            if (result > 0)
                return Ok(result);

            return BadRequest("Registration Failed");
        }

        [HttpGet("list")]
        public IActionResult GetEmployees()
        {
            var data = _service.GetAllEmployees();

            return Ok(data);
        }
        [HttpPut("update")]
        public IActionResult UpdateEmployee([FromForm]EmployeeUpdateDTO emp)
        {
            int result = _service.UpdateEmployee(emp);

            if (result > 0)
                return Ok(result);

            return BadRequest("Update Failed");
        }
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            int result = _service.DeleteEmployee(id);

            if (result > 0)
                return Ok(result);

            return BadRequest("Delete Failed");
        }
    }
}
