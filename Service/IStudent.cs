using StudentManagementWiev.DBfolder;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;

namespace StudentManagementWiev.Service
{
    public interface IStudent
    {
        public  Task<List<Students>> GetStudents(string? search,string? sortby);
        public Task<Students> UbdateStudent(CreateStudentDtos std);
        public Task<Students> UbdateStudent(UpdateStudentDto std,int id);
        public Task<string> DeleteStudent(int id);
        public Task<Students> GetById(int id);
    }
}
