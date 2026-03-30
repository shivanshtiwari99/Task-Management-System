using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.DTOs
{
    public class GetallRejected
    {
        // Rejected Table
        public int? id { get; set; }
        public int T_ID { get; set; }
        public int T_EMP_ID { get; set; }
        public string? Comment { get; set; }

        //Task Table
        public string T_TaskTitle { get; set; }
        public int T_P_ID { get; set; }
        public DateTime T_StartDate { get; set; }
        public DateTime T_CompletionDate { get; set; }
        public string T_TaskStatus { get; set; }
        public string T_Comment { get; set; }
        public int T_Status { get; set; }

        //Employee Table
        public string Emp_Name {get;set;}
        public string Emp_Email { get; set; }
        public DateTime Emp_Dob { get; set; }
        public string Emp_Mobile { get; set; }
        public string Emp_Gender { get; set; }
        public string Emp_Address { get; set; }
        public string Emp_ProfilePath { get; set; }
        public int Emp_Status { get; set; }

        //Project Table
        public string P_Title { get; set; }
        public string P_Description { get; set; }
        public DateTime P_StartDate { get; set; }
        public DateTime P_CompletionDate { get; set; }
        public string P_FilePath { get; set; }
        public int P_Status { get; set; }

    }
}
