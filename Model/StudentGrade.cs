using System.ComponentModel.DataAnnotations;
using static StudentManagementWiev.Model.GradeEnum;

namespace StudentManagementWiev.Model
{
    public class StudentGrade
    {
        [Key]
     public int Id {  get; set; }
     public int StudentId { get; set; }
     public Student student { get; set; }
     public int SubjectId { get; set; }
     public Subject Subject { get; set; }
     public int Score { get; set; }
    public Grade grade { get; set; }
     public Samester samester { get; set; }
    }
}
