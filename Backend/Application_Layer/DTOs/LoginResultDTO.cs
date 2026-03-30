using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.DTOs
{
    public class LoginResultDTO
    {
        public int? Emp_Id { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
