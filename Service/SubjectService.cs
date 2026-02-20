using Microsoft.EntityFrameworkCore;
using StudentManagementWiev.DBfolder;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;

namespace StudentManagementWiev.Service
{
    public class SubjectService : ISubjectService
    {
        public readonly StudentDb _context;
        public SubjectService(StudentDb context)
        {
            _context = context;
        }
        public async Task<List<Subject>> GetSubjects()
        {
            var SubjectData = await _context.Subjects.ToListAsync();
            return SubjectData;
        }
        public async Task<IResult> CreateSubject(CreateSubjectDto crateSubject)
        {
            var SubjectCode = await _context.Subjects.AnyAsync(m => m.SubjectCode == crateSubject.SubjectCode);
            if (SubjectCode)
            {
                return Results.BadRequest("the subject code already exist");
            }
            Subject subject = new Subject()
            {
                SubjectName = crateSubject.SubjectName,
                SubjectCode = crateSubject.SubjectCode,
                CreditHours = crateSubject.CreditHours,
            };
            await _context.Subjects.AddAsync(subject);
            await _context.SaveChangesAsync();

            return Results.Ok();
        }
        public async Task<IResult> DeleteSubject(int id)
        {
            var Data = await _context.Subjects.FindAsync(id);
            if (Data == null)
            {
                return Results.BadRequest("Wrong Id");
            }
            _context.Subjects.Remove(Data);
            await _context.SaveChangesAsync();
            return Results.Ok("Delete Successfully");
        }
        public async Task<IResult> UpdateSubject(UpdateSubjectDto updateSubject, int id)
        {

            var ExistinRecord = await _context.Subjects.FindAsync(id);



            if (updateSubject.SubjectName != null)
            {
                ExistinRecord.SubjectName = updateSubject.SubjectName;
            }
            if (updateSubject.SubjectCode != null)
            {
                var CheckcodeID = await _context.Subjects.AnyAsync(m => m.SubjectCode == updateSubject.SubjectCode);
                if (CheckcodeID)
                {
                    return Results.BadRequest("codeid Already exist");
                }
                ExistinRecord.SubjectCode = updateSubject.SubjectCode;

            }
            if (updateSubject.CreditHours != null)
            {
                ExistinRecord.CreditHours = updateSubject.CreditHours;
            }
            await _context.SaveChangesAsync();
            return Results.Ok(ExistinRecord);
        }
        public async Task<IResult> GetById(int id)
        {
            var Data = await _context.Subjects.FindAsync(id);
            if (Data == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(Data);
        }
    }
}
