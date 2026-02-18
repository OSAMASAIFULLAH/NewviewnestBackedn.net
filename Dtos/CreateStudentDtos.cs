using System.ComponentModel.DataAnnotations;
using static StudentManagementWiev.Model.StudentEnum;

namespace StudentManagementWiev.Dtos
{
    public class CreateStudentDtos
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public int Age { get; set; }

        [Required]
        public string Class { get; set; } = null!;

        [Required]
        public Gender Gender { get; set; }
    }
}
