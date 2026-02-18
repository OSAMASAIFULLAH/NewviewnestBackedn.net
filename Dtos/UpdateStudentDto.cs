using System.ComponentModel.DataAnnotations;
using static StudentManagementWiev.Model.StudentEnum;

namespace StudentManagementWiev.Dtos
{
    public class UpdateStudentDto
    {
       
        public string Name { get; set; } = null!;

      
        public int Age { get; set; }

      
        public string Class { get; set; } = null!;

       
        public Gender Gender { get; set; }

    }
}
