using School.Domain.Entities;
using School.Domain.Repository;
using School.Infrastructure.Models;

namespace School.Infrastructure.Interfaces
{
    public interface IDepartmentRepository : IBaseRepository<Department>
    {
        Task<IEnumerable<DepartmentModel>> GetDepartmentsAsync();

        Task<DepartmentModel?> GetDepartmentByIdAsync(int id);
    }
}