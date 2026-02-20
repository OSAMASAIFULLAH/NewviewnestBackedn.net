using StudentManagementWiev.DBfolder;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;

namespace StudentManagementWiev.Service
{
    public interface IStudentService
    {
        public  Task<List<Student>> GetStudents(string? search,string? sortby);
        public Task<IResult> CreateStudent(CreateStudentDtos crateStudent);
        public Task<Student> UpdateStudent(UpdateStudentDto updateStudent,int id);
        public Task<string> DeleteStudent(int id);
        public Task<Student> GetById(int id);
    }
}
