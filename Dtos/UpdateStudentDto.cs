using System.ComponentModel.DataAnnotations;
using static StudentManagementWiev.Model.StudentEnum;

namespace StudentManagementWiev.Dtos
{
    public class UpdateStudentDto
    {

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public DateOnly DateOfBirst {  get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }


        public string Class { get; set; } = null!;

        
        public Gender Gender { get; set; }

    }
}
