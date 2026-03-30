using Application_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Interface
{
    public interface IRejectedTaskRepository
    {
        int AddRejectedTask(RejectedTaskDTO rejT);
        //int DeleteRejectedTask(RejectedTaskDTO rejT);
        List<GetallRejected> GetallRejected(int T_EMP_ID);
    }
}
