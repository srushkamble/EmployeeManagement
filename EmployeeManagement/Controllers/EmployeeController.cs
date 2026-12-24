using EmployeeManagement.BLL.DTOs;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Entities;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {
            private readonly IEmployeeService _employeeService;

            public EmployeeController(IEmployeeService employeeService)
            {
                _employeeService = employeeService;
            }

        // GET: api/Employee
        [HttpGet]
        public async Task<IActionResult> GetAll( int pageNumber = 1,int pageSize = 10, string? search = null, int? departmentId = null, string? sortBy = null, string? sortOrder = "asc", bool? isActive = null, string? departmentName = null)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("Invalid pagination parameters.");

            if (departmentId.HasValue && departmentId.Value < 1)
                return BadRequest("Invalid department ID.");
            var allowedSortColumns = new[]
               {
                   "employeeid",
                   "employeename",
                   "salary"
               };

            if (!string.IsNullOrWhiteSpace(sortBy) &&
                !allowedSortColumns.Contains(sortBy.Trim().ToLower()))
            {
                return BadRequest("Invalid sortBy value.");
            }

            if (sortOrder != null &&
                sortOrder.ToLower() != "asc" &&
                sortOrder.ToLower() != "desc")
            {
                return BadRequest("Invalid sortOrder value.");
            }
            var employees = await _employeeService.GetAllAsync(
                pageNumber, pageSize, search, departmentId, sortBy, sortOrder, isActive, departmentName);

            return Ok(employees);
        }

        // GET: api/Employee/1
        [HttpGet("{id}")]
            public async Task<IActionResult> GetEmployeeById(int id)
            {
                var employee = await _employeeService.GetByIdAsync(id);

                if (employee == null)
                    return NotFound("Employee not found.");

                return Ok(employee);
            }

        // POST: api/Employee
        [Authorize(Roles = "Admin")]
        [HttpPost]
            public async Task<IActionResult> AddEmployee([FromBody] CreateEmployeeRequest request)
            {
                var employee = new Employee
                {
                    EmployeeName = request.EmployeeName,
                    Email = request.Email,
                    Mobile = request.Mobile,
                    Salary = request.Salary,
                    DepartmentId = request.DepartmentId,
                    IsActive = request.IsActive
                };
           
                var result = await _employeeService.AddAsync(employee);
           
                return CreatedAtAction(
                    nameof(GetEmployeeById),
                    new { id = result.EmployeeId },
                    result);
            }

        // PUT: api/Employee/1
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee( int id, [FromBody] UpdateEmployeeRequest request)
        {
            var result = await _employeeService.UpdateAsync(id, request);

            if (!result)
                return NotFound("Employee not found.");

            return Ok("Employee updated successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteAsync(id);

            if (!result)
                return NotFound("Employee not found.");

            return Ok("Employee deleted successfully.");
        }

       
    }
}
