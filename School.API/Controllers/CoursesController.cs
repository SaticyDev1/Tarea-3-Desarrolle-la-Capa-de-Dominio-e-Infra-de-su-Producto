using Microsoft.AspNetCore.Mvc;
using School.Domain.Entities;
using School.Infrastructure.Interfaces;
using School.Infrastructure.Models;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public CoursesController(
            ICourseRepository courseRepository,
            IDepartmentRepository departmentRepository)
        {
            _courseRepository = courseRepository;
            _departmentRepository = departmentRepository;
        }

        // GET: api/Courses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseModel>>> GetAll()
        {
            IEnumerable<CourseModel> courses =
                await _courseRepository.GetCoursesAsync();

            return Ok(courses);
        }

        // GET: api/Courses/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CourseModel>> GetById(int id)
        {
            CourseModel? course =
                await _courseRepository.GetCourseByIdAsync(id);

            if (course is null)
            {
                return NotFound(new
                {
                    message = "El curso no fue encontrado."
                });
            }

            return Ok(course);
        }

        // GET: api/Courses/department/1
        [HttpGet("department/{departmentId:int}")]
        public async Task<ActionResult<IEnumerable<CourseModel>>>
            GetByDepartment(int departmentId)
        {
            Department? department =
                await _departmentRepository.GetByIdAsync(departmentId);

            if (department is null)
            {
                return NotFound(new
                {
                    message = "El departamento no fue encontrado."
                });
            }

            IEnumerable<CourseModel> courses =
                await _courseRepository
                    .GetByDepartmentAsync(departmentId);

            return Ok(courses);
        }

        // POST: api/Courses
        [HttpPost]
        public async Task<ActionResult> Create(CourseModel model)
        {
            Department? department =
                await _departmentRepository.GetByIdAsync(model.DepartmentId);

            if (department is null)
            {
                return BadRequest(new
                {
                    message = "El departamento seleccionado no existe."
                });
            }

            Course course = new()
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                Credits = model.Credits,
                DepartmentId = model.DepartmentId,
                IsActive = model.IsActive
            };

            await _courseRepository.AddAsync(course);

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.Id },
                new
                {
                    message = "Curso creado correctamente.",
                    id = course.Id
                });
        }

        // PUT: api/Courses/1
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(
            int id,
            CourseModel model)
        {
            Course? course =
                await _courseRepository.GetByIdAsync(id);

            if (course is null)
            {
                return NotFound(new
                {
                    message = "El curso no fue encontrado."
                });
            }

            Department? department =
                await _departmentRepository.GetByIdAsync(model.DepartmentId);

            if (department is null)
            {
                return BadRequest(new
                {
                    message = "El departamento seleccionado no existe."
                });
            }

            course.Name = model.Name.Trim();
            course.Description = model.Description?.Trim();
            course.Credits = model.Credits;
            course.DepartmentId = model.DepartmentId;
            course.IsActive = model.IsActive;
            course.UpdatedAt = DateTime.Now;

            await _courseRepository.UpdateAsync(course);

            return Ok(new
            {
                message = "Curso actualizado correctamente."
            });
        }

        // DELETE: api/Courses/1
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            Course? course =
                await _courseRepository.GetByIdAsync(id);

            if (course is null)
            {
                return NotFound(new
                {
                    message = "El curso no fue encontrado."
                });
            }

            await _courseRepository.DeleteAsync(id);

            return Ok(new
            {
                message = "Curso eliminado correctamente."
            });
        }
    }
}