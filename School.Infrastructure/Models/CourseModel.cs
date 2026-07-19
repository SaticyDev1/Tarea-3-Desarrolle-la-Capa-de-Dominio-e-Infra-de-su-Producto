using System.ComponentModel.DataAnnotations;

namespace School.Infrastructure.Models
{
    public class CourseModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Credits { get; set; }

        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public bool IsActive { get; set; } = true;
    }
}