using Application_Layer.DTOs;
using Application_Layer.Sevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace task_management.Controllers.Employee
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "employee")]
    public class empTaskController : ControllerBase
    {
        private readonly TaskService _task;
        private readonly RejectedTaskService _rej;

        public empTaskController(TaskService task,RejectedTaskService rej)
        {
            _task = task;
            _rej = rej;
        }

        [HttpGet("empassigned")]
        public IActionResult GetAllTasks(int Emp_Id)
        {
            var data = _task.GetEmpTasks(Emp_Id);
            return Ok(data);
        }

        [HttpGet("emppending")]
        public IActionResult GetPendingTasks(int Emp_Id)
        {
            var data = _task.GetEmpPendingTasks(Emp_Id);
            return Ok(data);
        }

        [HttpGet("empcompleted")]
        public IActionResult GetCompletedTasks(int Emp_Id)
        {
            var data = _task.GetEmpCompletedTasks(Emp_Id);
            return Ok(data);
        }
        [HttpPut("comment")]
        public IActionResult UpdateComment(TaskCommentDTO com)
            {
            int result = _task.UpdateComment(com);
            if (result > 0)
                return Ok(result);

            return BadRequest("Update Failed");
        }
        [HttpGet("rejected")]
        public IActionResult GetRejected(int T_EMP_ID)
        {
            var data=_rej.GetallRejected(T_EMP_ID);
            if(data.Count>0)
            {
                return Ok(data);
            }
            else
            {
                return BadRequest("Data Not Found try Again...");
            }
        }
    }
}