using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.DTOs
{
    public class TaskCommentDTO
    {
        public int T_Id { get; set; }
        public string? T_Comment { get; set; }
        public string? T_TaskStatus { get; set; } = "completed";
    }
}
