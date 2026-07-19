using Microsoft.AspNetCore.Mvc;
using School.Domain.Entities;
using School.Infrastructure.Interfaces;
using School.Infrastructure.Models;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentsController(
            IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        // GET: api/Departments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentModel>>> GetAll()
        {
            IEnumerable<DepartmentModel> departments =
                await _departmentRepository.GetDepartmentsAsync();

            return Ok(departments);
        }

        // GET: api/Departments/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DepartmentModel>> GetById(int id)
        {
            DepartmentModel? department =
                await _departmentRepository.GetDepartmentByIdAsync(id);

            if (department is null)
            {
                return NotFound(new
                {
                    message = "El departamento no fue encontrado."
                });
            }

            return Ok(department);
        }

        // POST: api/Departments
        [HttpPost]
        public async Task<ActionResult> Create(DepartmentModel model)
        {
            Department department = new()
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                IsActive = model.IsActive
            };

            await _departmentRepository.AddAsync(department);

            return CreatedAtAction(
                nameof(GetById),
                new { id = department.Id },
                new
                {
                    message = "Departamento creado correctamente.",
                    id = department.Id
                });
        }

        // PUT: api/Departments/1
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(
            int id,
            DepartmentModel model)
        {
            Department? department =
                await _departmentRepository.GetByIdAsync(id);

            if (department is null)
            {
                return NotFound(new
                {
                    message = "El departamento no fue encontrado."
                });
            }

            department.Name = model.Name.Trim();
            department.Description = model.Description?.Trim();
            department.IsActive = model.IsActive;
            department.UpdatedAt = DateTime.Now;

            await _departmentRepository.UpdateAsync(department);

            return Ok(new
            {
                message = "Departamento actualizado correctamente."
            });
        }

        // DELETE: api/Departments/1
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            Department? department =
                await _departmentRepository.GetByIdAsync(id);

            if (department is null)
            {
                return NotFound(new
                {
                    message = "El departamento no fue encontrado."
                });
            }

            await _departmentRepository.DeleteAsync(id);

            return Ok(new
            {
                message = "Departamento eliminado correctamente."
            });
        }
    }
}