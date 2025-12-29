using AddressBook.DAL.Repositories;
using AddressBook.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddressBook.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IGenericRepository<Department> _departmentRepository;

        public DepartmentService(IGenericRepository<Department> departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
        {
            return await _departmentRepository.GetAllAsync();
        }

        public async Task<Department> GetDepartmentByIdAsync(int id)
        {
            return await _departmentRepository.GetByIdAsync(id);
        }

        public async Task<Department> CreateDepartmentAsync(Department department)
        {
            department.CreatedDate = DateTime.Now;
            department.IsActive = true;
            return await _departmentRepository.AddAsync(department);
        }

        public async Task<Department> UpdateDepartmentAsync(int id, Department department)
        {
            var existing = await _departmentRepository.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.DepartmentName = department.DepartmentName;
            existing.IsActive = department.IsActive;

            return await _departmentRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            return await _departmentRepository.DeleteAsync(id);
        }
    }
}
