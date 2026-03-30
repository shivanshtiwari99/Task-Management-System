using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Layer.Entities
{
    public class Project
    {
        public int P_Id { get; set; }
        public string P_Title { get; set; }
        public string P_Description { get; set; }
        public DateTime P_StartDate { get; set; }
        public DateTime P_CompletionDate { get; set; }
        public string P_FilePath { get; set; }
    }
}
