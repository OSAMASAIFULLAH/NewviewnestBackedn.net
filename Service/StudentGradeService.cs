using Microsoft.EntityFrameworkCore;
using StudentManagementWiev.DBfolder;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;

namespace StudentManagementWiev.Service
{
    public class StudentGradeService:IStudentGrade
    {
        public readonly StudentDb _context;
        public StudentGradeService(StudentDb context)
        {
            _context = context;
        }

        public  async Task<List<StudentGrade>> GetStudentGrade()
        {
            var data = await _context.StudentGrades.ToListAsync();

            return data;
        }
        public  async Task<IResult> CreateStudentGrade(CreateStudentGradeDto createStudentGradeDto)
        {
            StudentGrade studentGrade = new StudentGrade()
            {
                StudentId = createStudentGradeDto.StudentId,
                SubjectId = createStudentGradeDto.SubjectId,
                Score = createStudentGradeDto.Score,
                grade = createStudentGradeDto.grade,
                samester = createStudentGradeDto.samester,
            };
            await _context.StudentGrades.AddAsync(studentGrade);

            return Results.Ok(studentGrade);

        }
        public async Task<IResult> DeleteStudentaGrade(int Id)
        {
         var Data= await _context.StudentGrades.FindAsync(Id);
            if (Data == null)
            {
                return Results.BadRequest("Wrong id");
            }
            _context.StudentGrades.Remove(Data);
            _context.SaveChanges();
            return Results.Ok(Data);
        }
    }
}
