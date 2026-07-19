using School.Domain.Core;
using System.ComponentModel.DataAnnotations;

namespace School.Domain.Entities
{
    public class Course : BaseEntity
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Credits { get; set; }

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}