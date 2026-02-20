using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using static StudentManagementWiev.Model.StudentEnum;

namespace StudentManagementWiev.Model
{
    public class Student
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string FirstName { get; set; } 
        public string LastName { get; set; } 
        public DateOnly DateOfBirth { get; set; }
        public string Email { get; set; }

        public string Class { get; set; } 
        public Gender Gender { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
