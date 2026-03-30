using Application_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Interface
{
    public interface ITaskRepository
    {
        int AddTask(TaskCreateDTO task);
        int UpdateTask(TaskUpdateDTO task);
        int DeleteTask(int id);
        List<TaskListDTO> GetAllTasks();
        List<TaskListDTO> GetPendingTasks();
        List<TaskListDTO> GetCompletedTasks();
        List<TaskListDTO> GetEmpTasks(int Emp_Id);
        List<TaskListDTO> GetEmpPendingTasks(int Emp_Id);
        List<TaskListDTO> GetEmpCompletedTasks(int Emp_Id);
        int updateComment(TaskCommentDTO com);
        int updateTaskStatus(TaskCommentDTO st);
        TaskListDTO GetTaskById(int id);
    }
}
