using Microsoft.EntityFrameworkCore;
using School.Domain.Entities;
using School.Infrastructure.Context;
using School.Infrastructure.Core;
using School.Infrastructure.Interfaces;
using School.Infrastructure.Models;

namespace School.Infrastructure.Repositories
{
    public class CourseRepository
        : BaseRepository<Course>, ICourseRepository
    {
        public CourseRepository(SchoolContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<CourseModel>> GetCoursesAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .Include(course => course.Department)
                .Select(course => new CourseModel
                {
                    Id = course.Id,
                    Name = course.Name,
                    Description = course.Description,
                    Credits = course.Credits,
                    DepartmentId = course.DepartmentId,
                    DepartmentName = course.Department != null
                        ? course.Department.Name
                        : null,
                    IsActive = course.IsActive
                })
                .ToListAsync();
        }

        public async Task<CourseModel?> GetCourseByIdAsync(int id)
        {
            return await _context.Courses
                .AsNoTracking()
                .Include(course => course.Department)
                .Where(course => course.Id == id)
                .Select(course => new CourseModel
                {
                    Id = course.Id,
                    Name = course.Name,
                    Description = course.Description,
                    Credits = course.Credits,
                    DepartmentId = course.DepartmentId,
                    DepartmentName = course.Department != null
                        ? course.Department.Name
                        : null,
                    IsActive = course.IsActive
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<CourseModel>>
            GetByDepartmentAsync(int departmentId)
        {
            return await _context.Courses
                .AsNoTracking()
                .Include(course => course.Department)
                .Where(course => course.DepartmentId == departmentId)
                .Select(course => new CourseModel
                {
                    Id = course.Id,
                    Name = course.Name,
                    Description = course.Description,
                    Credits = course.Credits,
                    DepartmentId = course.DepartmentId,
                    DepartmentName = course.Department != null
                        ? course.Department.Name
                        : null,
                    IsActive = course.IsActive
                })
                .ToListAsync();
        }
    }
}