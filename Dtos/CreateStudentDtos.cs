using System.ComponentModel.DataAnnotations;
using static StudentManagementWiev.Model.StudentEnum;

namespace StudentManagementWiev.Dtos
{
    public class CreateStudentDtos
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public DateOnly DateOfbirst { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Class { get; set; } = null!;

        [Required]
        public Gender Gender { get; set; }
    }
}
