using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.Core.IServices;

public interface IEmployeeService
{
    Task<List<Employee>> GetEmployeesAsync();
}
