using Microsoft.EntityFrameworkCore;
using StudentManagementWiev.Model;
namespace StudentManagementWiev.DBfolder
{
    public class StudentDb:DbContext
    {
        public StudentDb(DbContextOptions<StudentDb> options) : base(options) { }
        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<StudentGrade> StudentGrades { get;set; }
    }
}
