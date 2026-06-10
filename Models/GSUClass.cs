using System.ComponentModel.DataAnnotations;

namespace MPClassApp.Models
{
    public class GSUClass
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Number { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public int Credit { get; set; }

        [Required]
        public int Capacity { get; set; }
    }
}