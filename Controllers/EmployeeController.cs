using Microsoft.AspNetCore.Mvc;
using SytemTextJsonGenerator.Core.IServices;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("GetEmployees")]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _employeeService.GetEmployeesAsync();
            return Ok(employees);
        }
    }
}
