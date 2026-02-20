using StudentManagementWiev.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static StudentManagementWiev.Model.GradeEnum;

namespace StudentManagementWiev.Dtos
{
    public class CreateStudentGradeDto
    {
        [Required]
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        [Required]
        [ForeignKey("Subject")]
        public int SubjectId { get; set; }
        [Required]
        public int Score { get; set; }
        [Required]
        public Grade grade { get; set; }
        [Required]
        public Samester samester { get; set; }
    }
}
