using EmployeeManagement.BLL.DTOs;
using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Entities;
using EmployeeManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<PagedResponseDto<EmployeeResponseDto>> GetAllAsync( int pageNumber, int pageSize, string? search,  int? departmentId, string? sortBy, string? sortOrder, bool? isActive, string? departmentName)
        {
            var employees = await _employeeRepository.GetAllAsync(
                pageNumber, pageSize, search, departmentId, sortBy, sortOrder, isActive, departmentName);

            var totalRecords = await _employeeRepository.GetTotalCountAsync(
                search, departmentId, isActive, departmentName);

            var employeeDtos = employees.Select(e => new EmployeeResponseDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Mobile = e.Mobile,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department?.DepartmentName,
                IsActive = e.IsActive
            }).ToList();

            return new PagedResponseDto<EmployeeResponseDto>
            {
                Data = employeeDtos,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(
                    (double)totalRecords / pageSize)
            };
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                return null;

            return new EmployeeResponseDto
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                Email = employee.Email,
                Mobile = employee.Mobile,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.DepartmentName,
                IsActive = employee.IsActive
            };
        }

        public async Task<Employee> AddAsync(Employee employee)
        {
            return await _employeeRepository.AddAsync(employee);
        }

        public async Task<bool> UpdateAsync(int id, UpdateEmployeeRequest request)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                return false;

            employee.EmployeeName = request.EmployeeName;
            employee.Email = request.Email;
            employee.Mobile = request.Mobile;
            employee.Salary = request.Salary;
            employee.DepartmentId = request.DepartmentId;
            employee.IsActive = request.IsActive;

            return await _employeeRepository.UpdateAsync(employee);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _employeeRepository.DeleteAsync(id);
        }
    }
}
