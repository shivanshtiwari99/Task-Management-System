using Application_Layer.Sevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace task_management.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class CountController : ControllerBase
    {
        private readonly EmployeeService _emp;
        private readonly ProjectService _proj;
        private readonly TaskService _task;

        public CountController(EmployeeService emp, ProjectService proj, TaskService task)
        {
            _emp = emp;
            _proj = proj;
            _task = task;
        }
        [HttpGet("dashcount")]
        public IActionResult DashboardCount()
        {
            var data = new
            {   
                // Total Counts
                totalEmployees = _emp.GetAllEmployees().Count,
                totalProjects = _proj.GetAllProjects().Count,
                totalTasks = _task.GetAllTasks().Count,
                pendingTasks = _task.GetPendingTasks().Count,
                completedTasks=_task.GetCompletedTasks().Count,
                // Total Lists
                totalTasksList = _task.GetAllTasks(),
                pendingTasksList = _task.GetPendingTasks(),
                completedTasksList = _task.GetCompletedTasks(),
            };

            return Ok(data);
        }

    }
}
