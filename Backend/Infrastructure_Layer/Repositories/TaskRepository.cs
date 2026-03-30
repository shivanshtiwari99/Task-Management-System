using Application_Layer.DTOs;
using Application_Layer.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure_Layer.Repositories
{
    public class TaskRepository:ITaskRepository
    {
        private readonly IConfiguration _config;

        public TaskRepository(IConfiguration config)
        {
            _config = config;
        }
        public int AddTask(TaskCreateDTO task)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", 1);
                    cmd.Parameters.AddWithValue("@T_TaskTitle", task.T_TaskTitle);
                    cmd.Parameters.AddWithValue("@T_Emp_Id", task.T_Emp_Id);
                    cmd.Parameters.AddWithValue("@T_P_ID", task.T_P_ID);
                    cmd.Parameters.AddWithValue("@T_StartDate", task.T_StartDate);
                    cmd.Parameters.AddWithValue("@T_CompletionDate", task.T_CompletionDate);

                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }

            return result;
        }

        public int UpdateTask(TaskUpdateDTO task)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", 2);
                    cmd.Parameters.AddWithValue("@T_ID", task.T_ID);
                    cmd.Parameters.AddWithValue("@T_TaskTitle", task.T_TaskTitle);
                    cmd.Parameters.AddWithValue("@T_Emp_Id", task.T_Emp_Id);
                    cmd.Parameters.AddWithValue("@T_P_ID", task.T_P_ID);
                    cmd.Parameters.AddWithValue("@T_StartDate", task.T_StartDate);
                    cmd.Parameters.AddWithValue("@T_CompletionDate", task.T_CompletionDate);
                    cmd.Parameters.AddWithValue("@T_Status", task.T_Status);
                    cmd.Parameters.AddWithValue("@T_TaskStatus", task.T_TaskStatus); // 👈 important

                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }

            return result;
        }

        public int DeleteTask(int id)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", 3);
                    cmd.Parameters.AddWithValue("@T_ID", id);

                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }

            return result;
        }

        public List<TaskListDTO> GetAllTasks()
        {
            List<TaskListDTO> list = new List<TaskListDTO>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 4);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new TaskListDTO
                            {
                                T_ID = Convert.ToInt32(dr["T_ID"]),
                                T_TaskTitle = dr["T_TaskTitle"].ToString(),
                                T_Emp_Id = Convert.ToInt32(dr["T_Emp_Id"]),
                                T_P_ID = Convert.ToInt32(dr["T_P_ID"]),
                                T_StartDate = Convert.ToDateTime(dr["T_StartDate"]),
                                T_CompletionDate = Convert.ToDateTime(dr["T_CompletionDate"]),
                                T_Status = Convert.ToBoolean(dr["T_Status"]),
                                T_TaskStatus = dr["T_TaskStatus"].ToString(),

                                Emp_Name = dr["Emp_Name"].ToString(),   // 👈 join
                                P_Title = dr["P_Title"].ToString()      // 👈 join
                            });
                        }
                    }
                }
            }

            return list;
        }

        public List<TaskListDTO> GetPendingTasks()
        {
            List<TaskListDTO> list = new List<TaskListDTO>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 6);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new TaskListDTO
                            {
                                T_ID = Convert.ToInt32(dr["T_ID"]),
                                T_TaskTitle = dr["T_TaskTitle"].ToString(),
                                T_Emp_Id = Convert.ToInt32(dr["T_Emp_Id"]),
                                T_P_ID = Convert.ToInt32(dr["T_P_ID"]),
                                T_StartDate = Convert.ToDateTime(dr["T_StartDate"]),
                                T_CompletionDate = Convert.ToDateTime(dr["T_CompletionDate"]),
                                T_Status = Convert.ToBoolean(dr["T_Status"]),
                                T_TaskStatus = dr["T_TaskStatus"].ToString(),

                                Emp_Name = dr["Emp_Name"].ToString(),   // 👈 join
                                P_Title = dr["P_Title"].ToString()      // 👈 join
                            });
                        }
                    }
                }
            }

            return list;
        }

        public List<TaskListDTO> GetCompletedTasks()
        {
            List<TaskListDTO> list = new List<TaskListDTO>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 7);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new TaskListDTO
                            {
                                T_ID = Convert.ToInt32(dr["T_ID"]),
                                T_TaskTitle = dr["T_TaskTitle"].ToString(),
                                T_Emp_Id = Convert.ToInt32(dr["T_Emp_Id"]),
                                T_P_ID = Convert.ToInt32(dr["T_P_ID"]),
                                T_StartDate = Convert.ToDateTime(dr["T_StartDate"]),
                                T_CompletionDate = Convert.ToDateTime(dr["T_CompletionDate"]),
                                T_Status = Convert.ToBoolean(dr["T_Status"]),
                                T_TaskStatus = dr["T_TaskStatus"].ToString(),

                                Emp_Name = dr["Emp_Name"].ToString(),   
                                P_Title = dr["P_Title"].ToString()      
                            });
                        }
                    }
                }
            }

            return list;
        }
    
        public List<TaskListDTO> GetEmpTasks(int Emp_Id)
        {
            List<TaskListDTO> list = new List<TaskListDTO>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 8);
                    cmd.Parameters.AddWithValue("@T_Emp_Id", Emp_Id);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new TaskListDTO
                            {
                                T_ID = Convert.ToInt32(dr["T_ID"]),
                                T_TaskTitle = dr["T_TaskTitle"].ToString(),
                                T_Emp_Id = Convert.ToInt32(dr["T_Emp_Id"]),
                                T_P_ID = Convert.ToInt32(dr["T_P_ID"]),
                                T_StartDate = Convert.ToDateTime(dr["T_StartDate"]),
                                T_CompletionDate = Convert.ToDateTime(dr["T_CompletionDate"]),
                                T_Status = Convert.ToBoolean(dr["T_Status"]),
                                T_TaskStatus = dr["T_TaskStatus"].ToString(),

                                Emp_Name = dr["Emp_Name"].ToString(),   // 👈 join
                                P_Title = dr["P_Title"].ToString()      // 👈 join
                            });
                        }
                    }
                }
            }

            return list;
        }

        public List<TaskListDTO> GetEmpPendingTasks(int Emp_Id)
        {
            List<TaskListDTO> list = new List<TaskListDTO>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 9);
                    cmd.Parameters.AddWithValue("@T_Emp_Id", Emp_Id);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new TaskListDTO
                            {
                                T_ID = Convert.ToInt32(dr["T_ID"]),
                                T_TaskTitle = dr["T_TaskTitle"].ToString(),
                                T_Emp_Id = Convert.ToInt32(dr["T_Emp_Id"]),
                                T_P_ID = Convert.ToInt32(dr["T_P_ID"]),
                                T_StartDate = Convert.ToDateTime(dr["T_StartDate"]),
                                T_CompletionDate = Convert.ToDateTime(dr["T_CompletionDate"]),
                                T_Status = Convert.ToBoolean(dr["T_Status"]),
                                T_TaskStatus = dr["T_TaskStatus"].ToString(),

                                Emp_Name = dr["Emp_Name"].ToString(),   // 👈 join
                                P_Title = dr["P_Title"].ToString()      // 👈 join
                            });
                        }
                    }
                }
            }

            return list;
        }

        public List<TaskListDTO> GetEmpCompletedTasks(int Emp_Id)
        {
            List<TaskListDTO> list = new List<TaskListDTO>();
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 10);
                    cmd.Parameters.AddWithValue("@T_Emp_Id", Emp_Id);
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new TaskListDTO
                            {
                                T_ID = Convert.ToInt32(dr["T_ID"]),
                                T_TaskTitle = dr["T_TaskTitle"].ToString(),
                                T_Emp_Id = Convert.ToInt32(dr["T_Emp_Id"]),
                                T_P_ID = Convert.ToInt32(dr["T_P_ID"]),
                                T_StartDate = Convert.ToDateTime(dr["T_StartDate"]),
                                T_CompletionDate = Convert.ToDateTime(dr["T_CompletionDate"]),
                                T_Status = Convert.ToBoolean(dr["T_Status"]),
                                T_TaskStatus = dr["T_TaskStatus"].ToString(),

                                Emp_Name = dr["Emp_Name"].ToString(),   // 👈 join
                                P_Title = dr["P_Title"].ToString()      // 👈 join
                            });
                        }
                    }
                }
            }
            return list;
        }

        public int updateComment(TaskCommentDTO com)
        {
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_taskComment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@T_Id", com.T_Id);
                    cmd.Parameters.AddWithValue("@T_Comment", com.T_Comment);
                    cmd.Parameters.AddWithValue("@action", "ucomment");
                    con.Open();
                    int res = cmd.ExecuteNonQuery();
                    return res;
                }
            }
        }
        public int updateTaskStatus(TaskCommentDTO st)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_taskComment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", "ustatus");
                    cmd.Parameters.AddWithValue("@T_ID", st.T_Id);
                    cmd.Parameters.AddWithValue("@T_TaskStatus", st.T_TaskStatus); 

                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }

            return result;
        }

        public TaskListDTO GetTaskById(int id)
        {
            TaskListDTO task = null;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Task", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", 5);
                    cmd.Parameters.AddWithValue("@T_ID", id);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            task = new TaskListDTO
                            {
                                T_ID = Convert.ToInt32(dr["T_ID"]),
                                T_TaskTitle = dr["T_TaskTitle"].ToString(),
                                T_Emp_Id = Convert.ToInt32(dr["T_Emp_Id"]),
                                T_P_ID = Convert.ToInt32(dr["T_P_ID"]),
                                T_StartDate = Convert.ToDateTime(dr["T_StartDate"]),
                                T_CompletionDate = Convert.ToDateTime(dr["T_CompletionDate"]),
                                T_Status = Convert.ToBoolean(dr["T_Status"]),
                                T_TaskStatus = dr["T_TaskStatus"].ToString(),
                                T_Comment = dr["T_Comment"].ToString(),
                                Emp_Name = dr["Emp_Name"].ToString(),   
                                P_Title = dr["P_Title"].ToString()
                            };
                        }
                    }
                }
            }

            return task;
        }
    }
}
