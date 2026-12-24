using EmployeeManagement.BLL.DTOs;
using EmployeeManagement.DAL.Entities;

namespace EmployeeManagement.BLL.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentResponseDto>> GetAllAsync();

        Task<DepartmentResponseDto?> GetByIdAsync(int id);

        Task<Department> AddAsync(CreateDepartmentRequest request);

        Task<bool> UpdateAsync(int id, UpdateDepartmentRequest request);

        Task<bool> DeleteAsync(int id);
    }
}