using Application_Layer.Sevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace task_management.Controllers.Employee
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "employee")]
    public class empCountController : ControllerBase
    {
        private readonly TaskService _task;
        private readonly RejectedTaskService _rej;

        public empCountController(TaskService task,RejectedTaskService rej)
        {
            _task = task;
            _rej = rej;
        }
        [HttpGet("empdashcount")]
        public IActionResult DashboardCount(int Emp_Id,int T_EMP_ID)
        {
            var data = new
            {
                totalTasks = _task.GetEmpTasks(Emp_Id).Count,
                pendingTasks = _task.GetEmpPendingTasks(Emp_Id).Count,
                completedTasks = _task.GetEmpCompletedTasks(Emp_Id).Count,
                rejectedTasks = _rej.GetallRejected(T_EMP_ID).Count
            };

            return Ok(data);
        }

    }

}
