using Application_Layer.DTOs;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Interface
{
    public interface IEmployeeRepository
    {
        int RegisterEmployee(EmployeeRegDTO emp,string password);
        List<Employee> GetAllEmployees();
        int UpdateEmployee(EmployeeUpdateDTO emp);
        int DeleteEmployee(int id);
    }
}
