using Microsoft.EntityFrameworkCore;
using StudentManagementWiev.Model;
namespace StudentManagementWiev.DBfolder
{
    public class StudentDb:DbContext
    {
        public StudentDb(DbContextOptions<StudentDb> options) : base(options) { }
        public DbSet<Students> StudentsWiev { get; set; }
    }
}
