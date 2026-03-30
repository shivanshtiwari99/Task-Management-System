using Application_Layer.DTOs;
using Application_Layer.Sevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace task_management.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "admin")]
    public class TaskController : ControllerBase
    {
        private readonly TaskService _service;
        private readonly RejectedTaskService _rejec;

        public TaskController(TaskService service,RejectedTaskService rejec)
        {
            _service = service;
            _rejec = rejec;
        }

        [HttpPost("add")]
        public IActionResult AddTask(TaskCreateDTO task)
        {
            int result = _service.AddTask(task);

            if (result > 0)
                return Ok(result);

            return BadRequest("Failed");
        }
        [HttpPut("update")]
        public IActionResult UpdateTask(TaskUpdateDTO task)
        {
            int result = _service.UpdateTask(task);

            if (result > 0)
                return Ok(result);

            return BadRequest("Update Failed");
        }

        [HttpPut("ustatus")]
        public IActionResult updateTaskStatus(TaskCommentDTO st)
        {
            int result = _service.updateTaskStatus(st);

            if (result > 0)
                return Ok(result);

            return BadRequest("Update Failed");
        }

        [HttpDelete("delete/{id}")]
        public IActionResult DeleteTask(int id)
        {
            int result = _service.DeleteTask(id);

            if (result > 0)
                return Ok(result);

            return BadRequest("Delete Failed");
        }
        [HttpGet("list")]
        public IActionResult GetAllTasks()
        {
            var data = _service.GetAllTasks();
            return Ok(data);
        }
        [HttpGet("get/{id}")]
        public IActionResult GetTaskById(int id)
        {
            var data = _service.GetTaskById(id);

            if (data != null)
                return Ok(data);

            return NotFound();
        }
        [HttpPost("addRejected")]
        public IActionResult AddRejectedTask(RejectedTaskDTO rejT)
        {
            var res= _rejec.AddRejectedTask(rejT);
            if(res>0)
            {
                return Ok(res);
            }
            return BadRequest("Already Exists");
        }
        //[HttpDelete("deleteRejected")]
        //public IActionResult DeleteRejectedTask(RejectedTaskDTO rejT)
        //{
        //    var res = _rejec.DeleteRejectedTask(rejT);
        //    if (res > 0)
        //    {
        //        return Ok(res);
        //    }
        //    return BadRequest("Deletion Failed");
        //}
    }
}
