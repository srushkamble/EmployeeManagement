using EmployeeManagement.DAL.Context;
using EmployeeManagement.DAL.Entities;
using EmployeeManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.DAL.Repositories.Implementations
{
    public class EmployeeRepository: IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> GetTotalCountAsync(string? search, int? departmentId, bool? isActive, string? departmentName)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.EmployeeName.Contains(search) ||
                    e.Email.Contains(search) ||
                    (e.Mobile != null && e.Mobile.Contains(search)));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }
            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
                if (!string.IsNullOrWhiteSpace(departmentName))
                {
                    query = query.Where(e =>
                        e.Department.DepartmentName.Contains(departmentName));
                }
            }
            return await query.CountAsync();
        }

        public async Task<List<Employee>> GetAllAsync(int pageNumber, int pageSize, string? search, int? departmentId, string? sortBy, string? sortOrder, bool? isActive, string? departmentName)
        {
            var query = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.EmployeeName.Contains(search) ||
                    e.Email.Contains(search) ||
                    (e.Mobile != null && e.Mobile.Contains(search)));
            }
            if (departmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }
            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
            }
            if (!string.IsNullOrWhiteSpace(departmentName))
            {
                query = query.Where(e =>
                    e.Department.DepartmentName.Contains(departmentName));
            }
            bool descending = sortOrder?.ToLower() == "desc";

            query = (sortBy?.ToLower()) switch
            {
                "employeename" => descending
                    ? query.OrderByDescending(e => e.EmployeeName)
                    : query.OrderBy(e => e.EmployeeName),

                "salary" => descending
                    ? query.OrderByDescending(e => e.Salary)
                    : query.OrderBy(e => e.Salary),

                _ => descending
                    ? query.OrderByDescending(e => e.EmployeeId)
                    : query.OrderBy(e => e.EmployeeId)
            };


            return await query .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        public async Task<Employee> AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task<bool> UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
