using Application_Layer.DTOs;
using Application_Layer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Sevices
{
    public class TaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo)
        {
            _repo = repo;
        }
        public int AddTask(TaskCreateDTO task)
        {
            return _repo.AddTask(task);
        }
        public int UpdateTask(TaskUpdateDTO task)
        {
            return _repo.UpdateTask(task);
        }
        public int DeleteTask(int id)
        {
            return _repo.DeleteTask(id);
        }
        public List<TaskListDTO> GetAllTasks()
        {
            return _repo.GetAllTasks();
        }
        public List<TaskListDTO> GetPendingTasks()
        {
            return _repo.GetPendingTasks();
        }
        public List<TaskListDTO> GetCompletedTasks()
        {
            return _repo.GetCompletedTasks();
        }
        public List<TaskListDTO> GetEmpTasks(int Emp_Id)
        {
            return _repo.GetEmpTasks(Emp_Id);
        }
        public List<TaskListDTO> GetEmpPendingTasks(int Emp_Id)
        {
            return _repo.GetEmpPendingTasks(Emp_Id);
        }
        public List<TaskListDTO> GetEmpCompletedTasks(int Emp_Id)
        {
            return _repo.GetEmpCompletedTasks(Emp_Id);
        }
        public int UpdateComment(TaskCommentDTO com)
        {
            return _repo.updateComment(com);
        }
        public int updateTaskStatus(TaskCommentDTO st)
        {
            return _repo.updateTaskStatus(st);
        }
        public TaskListDTO GetTaskById(int id)
        {
            return _repo.GetTaskById(id);
        }
    }
}
