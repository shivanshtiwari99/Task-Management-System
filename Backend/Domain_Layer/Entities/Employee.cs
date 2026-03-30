using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Layer.Entities
{
    public class Employee
    {
        public int Emp_ID { get; set; }
        public string Emp_Name { get; set; }
        public string Emp_Email { get; set; }
        public string Emp_Password { get; set; }
        public DateTime Emp_DOB { get; set; }
        public string Emp_Mobile { get; set; }
        public string Emp_Gender { get; set; }
        public string Emp_Address { get; set; }
        public string Emp_ProfilePath { get; set; }
        public int Emp_Status { get; set; }
    }
}
