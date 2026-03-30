using Application_Layer.DTOs;
using Application_Layer.Interface;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Sevices
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly EmailService _email;
        private readonly IWebHostEnvironment _env;

        public EmployeeService(IEmployeeRepository repo,EmailService email, IWebHostEnvironment env)
        {
            _repo = repo;
            _email = email;
            _env = env;
        }

        public int Register(EmployeeRegDTO emp)
        {
            string folderPath = Path.Combine(_env.WebRootPath, "photos/profile");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(emp.Emp_Profile.FileName);

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                emp.Emp_Profile.CopyTo(stream);
            }

            emp.Emp_ProfilePath = "/photos/profile/" + fileName;

            string password = PasswordGenerator.GeneratePassword();

            int result = _repo.RegisterEmployee(emp, password);

            if (result > 0)
            {
                _email.SendEmail(emp.Emp_Email, emp.Emp_Name, password);
            }

            return result;
        }
        public List<Employee> GetAllEmployees()
        {
            return _repo.GetAllEmployees();
        }

        public int UpdateEmployee(EmployeeUpdateDTO emp)
        {
            string folderPath = Path.Combine(_env.WebRootPath, "photos/profile");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (emp.Emp_Profile != null)
            {
                if (!string.IsNullOrEmpty(emp.Emp_ProfilePath))
                {
                    string oldFilePath = Path.Combine(_env.WebRootPath, emp.Emp_ProfilePath.TrimStart('/'));

                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                    }
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(emp.Emp_Profile.FileName);
                string newFilePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    emp.Emp_Profile.CopyTo(stream);
                }

                emp.Emp_ProfilePath = "/photos/profile/" + fileName;
            }

            return _repo.UpdateEmployee(emp);
        }
        public int DeleteEmployee(int id)
        {
            return _repo.DeleteEmployee(id);
        }
    }
}
