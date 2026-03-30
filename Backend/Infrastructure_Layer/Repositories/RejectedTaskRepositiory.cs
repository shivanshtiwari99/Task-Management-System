using Application_Layer.DTOs;
using Application_Layer.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure_Layer.Repositories
{
    public class RejectedTaskRepositiory : IRejectedTaskRepository
    {
        private readonly IConfiguration _config;
        public RejectedTaskRepositiory(IConfiguration config)
        {
            _config = config;
        }
        public int AddRejectedTask(RejectedTaskDTO rejT)
        {
            int result = 0;
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_rejected", con))
                {
                    cmd.CommandType=CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@action", "addrejectedtasks");
                    cmd.Parameters.AddWithValue("@T_ID", rejT.T_ID);
                    cmd.Parameters.AddWithValue("@T_EMP_ID", rejT.T_EMP_ID);
                    cmd.Parameters.AddWithValue("@Comment", rejT.Comment);

                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }               
            }
            return result;
        }
        //public int DeleteRejectedTask(RejectedTaskDTO rejT)
        //{
        //    int res = 0;
        //    using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("sp_rejected", con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            cmd.Parameters.AddWithValue("@action", "deleterejectedtask");
        //            cmd.Parameters.AddWithValue("@T_ID",rejT.T_ID);

        //            con.Open();
        //            res=cmd.ExecuteNonQuery();
        //        }
        //    }
        //    return res;
        //}
        public List<GetallRejected> GetallRejected(int T_EMP_ID)
        {
            List<GetallRejected> list = new List<GetallRejected>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                
                using (SqlCommand cmd = new SqlCommand("sp_rejected", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@action", "getrejectedtask");
                    //cmd.Parameters.AddWithValue("@T_ID", grejT.T_ID);
                    cmd.Parameters.AddWithValue("@T_EMP_ID", T_EMP_ID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        
                        while (reader.Read())
                        {
                            GetallRejected rej = new GetallRejected();
                            rej.id = Convert.ToInt32(reader["id"]);
                            rej.T_ID = Convert.ToInt32(reader["T_ID"]);
                            rej.Comment = reader["comment"].ToString();
                            rej.T_EMP_ID = Convert.ToInt32(reader["T_Emp_Id"]); // Rejected Table

                            // Task Table 
                            rej.T_TaskTitle = reader["T_TaskTitle"].ToString();
                            rej.T_P_ID = Convert.ToInt32(reader["P_ID"]);
                            rej.T_StartDate = Convert.ToDateTime(reader["T_StartDate"]);
                            rej.T_CompletionDate = Convert.ToDateTime(reader["T_CompletionDate"]);
                            rej.T_Status = Convert.ToInt32(reader["T_Status"]);
                            rej.T_TaskStatus = reader["T_TaskStatus"].ToString();
                            rej.T_Comment = reader["T_Comment"].ToString();

                            //Emp Table
                            rej.Emp_Name = reader["Emp_Name"].ToString();
                            rej.Emp_Email = reader["Emp_Email"].ToString();
                            rej.Emp_Dob = Convert.ToDateTime(reader["Emp_DOB"]);
                            rej.Emp_Mobile = reader["Emp_Mobile"].ToString();
                            rej.Emp_Gender = reader["Emp_Gender"].ToString();
                            rej.Emp_Address = reader["Emp_Address"].ToString();
                            rej.Emp_ProfilePath = reader["Emp_ProfilePath"].ToString();
                            rej.Emp_Status = Convert.ToInt32(reader["Emp_Status"]);

                            //Project Table
                            rej.P_Title = reader["P_Title"].ToString();
                            rej.P_Description = reader["P_Description"].ToString();
                            rej.P_StartDate = Convert.ToDateTime(reader["P_StartDate"]);
                            rej.P_CompletionDate = Convert.ToDateTime(reader["P_CompletionDate"]);
                            rej.P_FilePath = reader["P_FilePath"].ToString();
                            rej.P_Status = Convert.ToInt32(reader["P_Status"]);

                            list.Add(rej);
                        }                                                        
                    }
                }
            }
            return list;
        }
    }
}
