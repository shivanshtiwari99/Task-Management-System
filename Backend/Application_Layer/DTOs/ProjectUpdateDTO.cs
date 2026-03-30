using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.DTOs
{
    public class ProjectUpdateDTO
    {
        public int P_ID { get; set; }
        public string P_Title { get; set; }
        public string P_Description { get; set; }
        public DateTime P_StartDate { get; set; }
        public DateTime P_CompletionDate { get; set; }
        public string? P_FilePath { get; set; }
        public IFormFile? File { get; set; } 

    }
}
