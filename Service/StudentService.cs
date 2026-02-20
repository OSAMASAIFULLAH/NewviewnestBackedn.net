using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementWiev.DBfolder;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;
using System.Net;

namespace StudentManagementWiev.Service
{
    public class StudentService : IStudentService
    {
        private readonly StudentDb? _context;
        public StudentService(StudentDb context)
        {
            _context = context;
        }
        public async Task<List<Student>> GetStudents(string? search = null, string? sortby = null)
        {
            List<Student> data = new List<Student>();
            List<Student> sortdata = new List<Student>();

            if (search == null)
            {
                data = await _context.Students.ToListAsync();
            }
            else
            {
                data = await _context.Students.Where(s => s.FirstName.Contains(search)).ToListAsync();
            }
            if (!string.IsNullOrEmpty(sortby))
            { 


            if (sortby.ToLower() == "name")
            {
                sortdata = data.OrderBy(s => s.FirstName).ToList(); }
            }
            else
            {
                sortdata = data;
            }
            return sortdata;

        }
        public async Task<IResult> CreateStudent(CreateStudentDtos createStudentDtos)
        {
            var checkEmailExist= await _context.Students.Where(m=>m.Email==createStudentDtos.Email).ToListAsync();
            if (checkEmailExist != null)
            {
                return Results.BadRequest("Email Already Exists");
            }

            if (createStudentDtos.DateOfbirst > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return Results.BadRequest("data of Birth can not be in future");
            }
            Student student = new Student()
            {
                FirstName = createStudentDtos.FirstName,
                LastName = createStudentDtos.LastName,
                DateOfBirth=createStudentDtos.DateOfbirst,
                Email=createStudentDtos.Email,
                Class = createStudentDtos.Class,
                Gender = createStudentDtos.Gender
            };
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return Results.Ok(student);
        }
        public async Task<Student> UpdateStudent(UpdateStudentDto updateStudentDto,int id)
        {
            var ExistinRecord = await _context.Students.FindAsync(id);
            var checkEmailExist = await _context.Students.Where(m => m.Email == updateStudentDto.Email).ToListAsync();
            if (checkEmailExist != null)
            {
                throw new Exception("email already exist");
            }

            if (updateStudentDto.DateOfBirst> DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new Exception("data of Birth can not be in future");
            }
            if (updateStudentDto.FirstName!=null)
            {
                ExistinRecord.FirstName= updateStudentDto.FirstName;
            }
            if (updateStudentDto.DateOfBirst != null)
            {
                ExistinRecord.DateOfBirth= updateStudentDto.DateOfBirst;
            }
            if (updateStudentDto.Class != null)
            {
                ExistinRecord.Class = updateStudentDto.Class;
            }
            if (updateStudentDto.Email != null)
            {
                ExistinRecord.Email = updateStudentDto.Email;
            }
            if (updateStudentDto.Gender != null)
            {
                ExistinRecord.Gender = updateStudentDto.Gender;
            }
            ExistinRecord.CreatedAt = DateTime.UtcNow;
           await _context.SaveChangesAsync();
           return ExistinRecord;
        }
        public async Task<string> DeleteStudent(int id)
        {
            var Student = await _context.Students.FindAsync(id);
            if (Student == null)
            {
                return "something went wrong";
            }
            _context.Students.Remove(Student);
            await _context.SaveChangesAsync();
            return "student delete succesfully";
        }
        public async Task<Student> GetById(int id)
        {
            var data = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }
    }
}
