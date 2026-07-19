using Microsoft.EntityFrameworkCore;
using School.Domain.Entities;
using School.Infrastructure.Context;
using School.Infrastructure.Core;
using School.Infrastructure.Interfaces;
using School.Infrastructure.Models;

namespace School.Infrastructure.Repositories
{
    public class DepartmentRepository
        : BaseRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(SchoolContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<DepartmentModel>> GetDepartmentsAsync()
        {
            return await _context.Departments
                .AsNoTracking()
                .Select(department => new DepartmentModel
                {
                    Id = department.Id,
                    Name = department.Name,
                    Description = department.Description,
                    IsActive = department.IsActive
                })
                .ToListAsync();
        }

        public async Task<DepartmentModel?> GetDepartmentByIdAsync(int id)
        {
            return await _context.Departments
                .AsNoTracking()
                .Where(department => department.Id == id)
                .Select(department => new DepartmentModel
                {
                    Id = department.Id,
                    Name = department.Name,
                    Description = department.Description,
                    IsActive = department.IsActive
                })
                .FirstOrDefaultAsync();
        }
    }
}