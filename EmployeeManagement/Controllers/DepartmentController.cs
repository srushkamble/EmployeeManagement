using EmployeeManagement.BLL.DTOs;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _departmentService.GetAllAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);

            if (department == null)
                return NotFound("Department not found.");

            return Ok(department);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentRequest request)
        {
            var result = await _departmentService.AddAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.DepartmentId },
                result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateDepartmentRequest request)
        {
            var result = await _departmentService.UpdateAsync(id, request);

            if (!result)
                return NotFound("Department not found.");

            return Ok("Department updated successfully.");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _departmentService.DeleteAsync(id);

            if (!result)
                return NotFound("Department not found.");

            return Ok("Department deleted successfully.");
        }
    }
}