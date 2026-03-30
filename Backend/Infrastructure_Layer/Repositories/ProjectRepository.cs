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
    public class ProjectRepository : IProjectRepository
    {
        private readonly IConfiguration _config;

        public ProjectRepository(IConfiguration config)
        {
            _config = config;
        }

        public int AddProject(ProjectCreateDTO project)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Project", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 1);
                    cmd.Parameters.AddWithValue("@P_Title", project.P_Title);
                    cmd.Parameters.AddWithValue("@P_Description", project.P_Description);
                    cmd.Parameters.AddWithValue("@P_StartDate", project.P_StartDate);
                    cmd.Parameters.AddWithValue("@P_CompletionDate", project.P_CompletionDate);
                    cmd.Parameters.AddWithValue("@P_FilePath", project.P_FilePath ?? "");
                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }
            return result;
        }

        public int UpdateProject(ProjectUpdateDTO project)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Project", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 2);
                    cmd.Parameters.AddWithValue("@P_ID", project.P_ID);
                    cmd.Parameters.AddWithValue("@P_Title", project.P_Title);
                    cmd.Parameters.AddWithValue("@P_Description", project.P_Description);
                    cmd.Parameters.AddWithValue("@P_StartDate", project.P_StartDate);
                    cmd.Parameters.AddWithValue("@P_CompletionDate", project.P_CompletionDate);
                    cmd.Parameters.AddWithValue("@P_FilePath", project.P_FilePath ?? "");
                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }
            return result;
        }

        public List<ProjectListDTO> GetAllProjects()
        {
            List<ProjectListDTO> list = new List<ProjectListDTO>();
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Project", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 4);
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        ProjectListDTO p = new ProjectListDTO();
                        p.P_ID = Convert.ToInt32(dr["P_ID"]);
                        p.P_Title = dr["P_Title"].ToString();
                        p.P_Description = dr["P_Description"].ToString();
                        p.P_StartDate = Convert.ToDateTime(dr["P_StartDate"]);
                        p.P_CompletionDate = Convert.ToDateTime(dr["P_CompletionDate"]);
                        p.P_FilePath = dr["P_FilePath"].ToString();
                        list.Add(p);
                    }
                }
            }
            return list;
        }

        public int DeleteProject(int id)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Project", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 3);
                    cmd.Parameters.AddWithValue("@P_ID", id);
                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }
            return result;
        }
    }
}
