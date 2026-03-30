using Application_Layer.DTOs;
using Application_Layer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Sevices
{
    public class RejectedTaskService
    {
        private readonly IRejectedTaskRepository _repo;

        public RejectedTaskService(IRejectedTaskRepository rejectedTask) 
        {
            _repo = rejectedTask;
        }
        public int AddRejectedTask(RejectedTaskDTO rejT)
        {
            return _repo.AddRejectedTask(rejT);
        }
        //public int DeleteRejectedTask(RejectedTaskDTO rejT)
        //{
        //    return _repo.DeleteRejectedTask(rejT);
        //}
        public List<GetallRejected> GetallRejected(int T_EMP_ID)
        {
            return _repo.GetallRejected(T_EMP_ID);
        }
    }
}
