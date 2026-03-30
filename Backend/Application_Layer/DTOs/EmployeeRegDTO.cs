using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Application_Layer.DTOs
{
    public class EmployeeRegDTO
    {
        public string Emp_Name { get; set; }
        public string Emp_Email { get; set; }
        public DateTime Emp_DOB { get; set; }
        public string Emp_Mobile { get; set; }
        public string Emp_Gender { get; set; }
        public string Emp_Address { get; set; }
        public string? Emp_ProfilePath { get; set; }
        public IFormFile Emp_Profile { get; set; }
    }
}
