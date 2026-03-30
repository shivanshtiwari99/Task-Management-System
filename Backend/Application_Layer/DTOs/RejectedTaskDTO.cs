using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.DTOs
{
    public class RejectedTaskDTO
    {
        public int? id { get; set; }
        public int? T_ID { get; set; }
        public int? T_EMP_ID { get; set; }
        public string? Comment { get; set; }
    }
}
