using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;

namespace StudentManagementWiev.Service
{
    public interface IStudentGrade
    {
        public Task<List<StudentGrade>> GetStudentGrade();
        public Task<IResult> CreateStudentGrade(CreateStudentGradeDto createStudentGradeDto);
        public Task<IResult> DeleteStudentaGrade(int Id);
    }
}
