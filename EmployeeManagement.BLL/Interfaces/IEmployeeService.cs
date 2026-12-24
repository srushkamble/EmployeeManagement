using EmployeeManagement.DAL.Entities;
using EmployeeManagement.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
namespace EmployeeManagement.BLL.Interfaces
{
    public interface IEmployeeService
    {

        Task<PagedResponseDto<EmployeeResponseDto>> GetAllAsync(int pageNumber, int pageSize, string? search, int? departmentId, string? sortBy, string? sortOrder, bool? isActive, string? departmentName);

        Task<EmployeeResponseDto?> GetByIdAsync(int id);

        Task<Employee> AddAsync(Employee employee);

        Task<bool> UpdateAsync(int id, UpdateEmployeeRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
