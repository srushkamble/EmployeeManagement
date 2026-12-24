using EmployeeManagement.BLL.DTOs;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Entities;
using EmployeeManagement.DAL.Repositories.Interfaces;

namespace EmployeeManagement.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<List<DepartmentResponseDto>> GetAllAsync()
        {
            var departments = await _departmentRepository.GetAllAsync();

            return departments.Select(d => new DepartmentResponseDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName,
                IsActive = d.IsActive
            }).ToList();
        }

        public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
        {
            var department = await _departmentRepository.GetByIdAsync(id);

            if (department == null)
                return null;

            return new DepartmentResponseDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                IsActive = department.IsActive
            };
        }

        public async Task<Department> AddAsync(CreateDepartmentRequest request)
        {
            var department = new Department
            {
                DepartmentName = request.DepartmentName,
                IsActive = request.IsActive
            };

            return await _departmentRepository.AddAsync(department);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDepartmentRequest request)
        {
            var department = await _departmentRepository.GetByIdAsync(id);

            if (department == null)
                return false;

            department.DepartmentName = request.DepartmentName;
            department.IsActive = request.IsActive;

            return await _departmentRepository.UpdateAsync(department);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _departmentRepository.DeleteAsync(id);
        }
    }
}