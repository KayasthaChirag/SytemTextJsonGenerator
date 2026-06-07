using Microsoft.AspNetCore.Mvc;

namespace SytemTextJsonGenerator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        [HttpGet("GetEmployees")]
        public IActionResult GetEmployees()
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

            return Ok(employees);
        }
    }
}
