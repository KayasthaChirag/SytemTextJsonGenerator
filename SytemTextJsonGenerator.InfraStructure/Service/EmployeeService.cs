using SytemTextJsonGenerator.Core.IServices;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.InfraStructure.Service;

public class EmployeeService : IEmployeeService
{
    public async Task<List<Employee>> GetEmployeesAsync()
    {
        var employees = new List<Employee>
        {
            new Employee
            {
                Id = 1,
                Name = "Rahul Sharma",
                Department = "IT",
                Salary = 75000
            },
            new Employee
            {
                Id = 2,
                Name = "Priya Patel",
                Department = "HR",
                Salary = 60000
            }
        };

        return employees;
    }
}
