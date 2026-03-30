using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application_Layer.Interface;
using Application_Layer.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Domain_Layer.Entities;


namespace Infrastructure_Layer.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _config;

        public EmployeeRepository(IConfiguration config)
        {
            _config = config;
        }

        public int RegisterEmployee(EmployeeRegDTO emp, string password)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Employee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", 1);
                    cmd.Parameters.AddWithValue("@Emp_Name", emp.Emp_Name);
                    cmd.Parameters.AddWithValue("@Emp_Email", emp.Emp_Email);
                    cmd.Parameters.AddWithValue("@Emp_Password", password);
                    cmd.Parameters.AddWithValue("@Emp_DOB", emp.Emp_DOB);
                    cmd.Parameters.AddWithValue("@Emp_Mobile", emp.Emp_Mobile);
                    cmd.Parameters.AddWithValue("@Emp_Gender", emp.Emp_Gender);
                    cmd.Parameters.AddWithValue("@Emp_Address", emp.Emp_Address);
                    cmd.Parameters.AddWithValue("@Emp_ProfilePath", emp.Emp_ProfilePath);

                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }

            return result;
        }

        public List<Employee> GetAllEmployees()
        {
            List<Employee> list = new List<Employee>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Employee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 4);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        Employee emp = new Employee();

                        emp.Emp_ID = Convert.ToInt32(dr["Emp_ID"]);
                        emp.Emp_Name = dr["Emp_Name"].ToString();
                        emp.Emp_Email = dr["Emp_Email"].ToString();
                        emp.Emp_Mobile = dr["Emp_Mobile"].ToString();
                        emp.Emp_DOB = Convert.ToDateTime(dr["Emp_DOB"]);
                        emp.Emp_Gender = dr["Emp_Gender"].ToString();
                        emp.Emp_Address = dr["Emp_Address"].ToString();
                        emp.Emp_ProfilePath = dr["Emp_ProfilePath"].ToString();
                        list.Add(emp);
                    }
                }
            }
            return list;
        }

        public int UpdateEmployee(EmployeeUpdateDTO emp)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Employee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Action", 2);
                    cmd.Parameters.AddWithValue("@Emp_ID", emp.Emp_ID);
                    cmd.Parameters.AddWithValue("@Emp_Name", emp.Emp_Name);
                    cmd.Parameters.AddWithValue("@Emp_DOB", emp.Emp_DOB);
                    cmd.Parameters.AddWithValue("@Emp_Mobile", emp.Emp_Mobile);
                    cmd.Parameters.AddWithValue("@Emp_Gender", emp.Emp_Gender);
                    cmd.Parameters.AddWithValue("@Emp_Address", emp.Emp_Address);
                    cmd.Parameters.AddWithValue("@Emp_ProfilePath", emp.Emp_ProfilePath);
                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }

            return result;
        }
        public int DeleteEmployee(int id)
        {
            int result = 0;

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Employee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", 3);
                    cmd.Parameters.AddWithValue("@Emp_ID", id);
                    con.Open();
                    result = cmd.ExecuteNonQuery();
                }
            }
            return result;
        }
    }
}
