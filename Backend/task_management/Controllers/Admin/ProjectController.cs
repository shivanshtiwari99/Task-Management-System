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
    public class ProjectController : ControllerBase
    {
        private readonly ProjectService _service;

        public ProjectController(ProjectService service)
        {
            _service = service;
        }

        [HttpPost("add")]
        public IActionResult AddProject([FromForm]ProjectCreateDTO project)
        {
            int result = _service.AddProject(project);

            if (result > 0)
                return Ok("Project Added");

            return BadRequest("Failed");
        }
        [HttpPut("update")]
        public IActionResult UpdateProject([FromForm]ProjectUpdateDTO project)
        {
            int result = _service.UpdateProject(project);

            if (result > 0)
                return Ok("Project Updated");

            return BadRequest("Update Failed");
        }
        [HttpGet("list")]
        public IActionResult GetAllProjects()
        {
            var data = _service.GetAllProjects();

            return Ok(data);
        }
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteProject(int id)
        {
            int result = _service.DeleteProject(id);

            if (result > 0)
                return Ok("Project Deleted");

            return BadRequest("Delete Failed");
        }
    }
}
