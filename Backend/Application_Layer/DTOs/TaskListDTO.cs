using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.DTOs
{
    public class TaskListDTO
    {
        public int T_ID { get; set; }
        public string T_TaskTitle { get; set; }
        public int T_Emp_Id { get; set; }
        public int T_P_ID { get; set; }
        public DateTime T_StartDate { get; set; }
        public DateTime T_CompletionDate { get; set; }
        public bool T_Status { get; set; }
        public string T_TaskStatus { get; set; }
        public string? T_Comment { get; set; }
        public string Emp_Name { get; set; }   // 👈 join
        public string P_Title { get; set; }    // 👈 join
    }
}
