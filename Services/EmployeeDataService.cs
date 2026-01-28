using System;
using System.Collections.Generic;
using System.Linq;
using AwsModernizationPoc.Models;

namespace AwsModernizationPoc.Services
{
    public static class EmployeeDataService
    {
        private static List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", DepartmentId = 1, HireDate = new DateTime(2020, 1, 15), Salary = 75000 },
            new Employee { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", DepartmentId = 2, HireDate = new DateTime(2019, 6, 10), Salary = 82000 },
            new Employee { Id = 3, FirstName = "Mike", LastName = "Johnson", Email = "mike.johnson@example.com", DepartmentId = 1, HireDate = new DateTime(2021, 3, 22), Salary = 68000 }
        };

        private static List<Department> _departments = new List<Department>
        {
            new Department { Id = 1, Name = "Engineering", Description = "Software development and engineering team", EmployeeCount = 2 },
            new Department { Id = 2, Name = "Sales", Description = "Sales and business development", EmployeeCount = 1 },
            new Department { Id = 3, Name = "Marketing", Description = "Marketing and communications", EmployeeCount = 0 },
            new Department { Id = 4, Name = "Human Resources", Description = "HR and employee management", EmployeeCount = 0 }
        };

        private static int _nextEmployeeId = 4;
        private static int _nextDepartmentId = 5;

        // Employee Operations
        public static List<Employee> GetAllEmployees()
        {
            var employees = _employees.ToList();
            foreach (var emp in employees)
            {
                var dept = _departments.FirstOrDefault(d => d.Id == emp.DepartmentId);
                emp.DepartmentName = dept?.Name ?? "Unknown";
            }
            return employees;
        }

        public static Employee GetEmployeeById(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                var dept = _departments.FirstOrDefault(d => d.Id == employee.DepartmentId);
                employee.DepartmentName = dept?.Name ?? "Unknown";
            }
            return employee;
        }

        public static List<Employee> SearchEmployees(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllEmployees();

            var employees = _employees.Where(e =>
                e.FirstName.Contains(searchTerm) ||
                e.LastName.Contains(searchTerm) ||
                e.Email.Contains(searchTerm)
            ).ToList();

            foreach (var emp in employees)
            {
                var dept = _departments.FirstOrDefault(d => d.Id == emp.DepartmentId);
                emp.DepartmentName = dept?.Name ?? "Unknown";
            }
            return employees;
        }

        public static void AddEmployee(Employee employee)
        {
            employee.Id = _nextEmployeeId++;
            _employees.Add(employee);
            UpdateDepartmentEmployeeCount(employee.DepartmentId);
        }

        public static void UpdateEmployee(Employee employee)
        {
            var existing = _employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existing != null)
            {
                int oldDeptId = existing.DepartmentId;

                existing.FirstName = employee.FirstName;
                existing.LastName = employee.LastName;
                existing.Email = employee.Email;
                existing.DepartmentId = employee.DepartmentId;
                existing.HireDate = employee.HireDate;
                existing.Salary = employee.Salary;

                if (oldDeptId != employee.DepartmentId)
                {
                    UpdateDepartmentEmployeeCount(oldDeptId);
                    UpdateDepartmentEmployeeCount(employee.DepartmentId);
                }
            }
        }

        public static void DeleteEmployee(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                int deptId = employee.DepartmentId;
                _employees.Remove(employee);
                UpdateDepartmentEmployeeCount(deptId);
            }
        }

        // Department Operations
        public static List<Department> GetAllDepartments()
        {
            return _departments.ToList();
        }

        public static Department GetDepartmentById(int id)
        {
            return _departments.FirstOrDefault(d => d.Id == id);
        }

        public static void AddDepartment(Department department)
        {
            department.Id = _nextDepartmentId++;
            department.EmployeeCount = 0;
            _departments.Add(department);
        }

        public static void UpdateDepartment(Department department)
        {
            var existing = _departments.FirstOrDefault(d => d.Id == department.Id);
            if (existing != null)
            {
                existing.Name = department.Name;
                existing.Description = department.Description;
                // EmployeeCount is managed automatically
            }
        }

        public static void DeleteDepartment(int id)
        {
            var hasEmployees = _employees.Any(e => e.DepartmentId == id);
            if (!hasEmployees)
            {
                var department = _departments.FirstOrDefault(d => d.Id == id);
                if (department != null)
                {
                    _departments.Remove(department);
                }
            }
        }

        public static bool DepartmentHasEmployees(int departmentId)
        {
            return _employees.Any(e => e.DepartmentId == departmentId);
        }

        private static void UpdateDepartmentEmployeeCount(int departmentId)
        {
            var department = _departments.FirstOrDefault(d => d.Id == departmentId);
            if (department != null)
            {
                department.EmployeeCount = _employees.Count(e => e.DepartmentId == departmentId);
            }
        }
    }
}
