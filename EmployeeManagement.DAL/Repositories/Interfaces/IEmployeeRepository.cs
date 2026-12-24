using EmployeeManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.DAL.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<int> GetTotalCountAsync(string? search, int? departmentId, bool? isActive, string? departmentName);
        Task<List<Employee>> GetAllAsync(int pageNumber, int pageSize, string? search, int? departmentId, string? sortBy, string? sortOrder, bool? isActive, string? departmentName);

        Task<Employee?> GetByIdAsync(int id);

        Task<Employee> AddAsync(Employee employee);

        Task<bool> UpdateAsync(Employee employee);

        Task<bool> DeleteAsync(int id);
      
    }
}
