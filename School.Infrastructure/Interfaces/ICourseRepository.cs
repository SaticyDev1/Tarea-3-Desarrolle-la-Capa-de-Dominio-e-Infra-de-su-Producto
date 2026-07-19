using School.Domain.Entities;
using School.Domain.Repository;
using School.Infrastructure.Models;

namespace School.Infrastructure.Interfaces
{
    public interface ICourseRepository : IBaseRepository<Course>
    {
        Task<IEnumerable<CourseModel>> GetCoursesAsync();

        Task<CourseModel?> GetCourseByIdAsync(int id);

        Task<IEnumerable<CourseModel>> GetByDepartmentAsync(int departmentId);
    }
}