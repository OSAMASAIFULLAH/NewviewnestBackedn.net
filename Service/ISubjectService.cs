using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;

namespace StudentManagementWiev.Service
{
    public interface ISubjectService
    {
        public Task<List<Subject>> GetSubjects();
        public Task<IResult> CreateSubject(CreateSubjectDto crateSubject);
        public Task<IResult> DeleteSubject(int id);
        public Task<IResult> UpdateSubject(UpdateSubjectDto updateSubject, int id);
        public Task<IResult> GetById(int id);
    }
}
