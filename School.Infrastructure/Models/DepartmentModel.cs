using System.ComponentModel.DataAnnotations;

namespace School.Infrastructure.Models
{
    public class DepartmentModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}