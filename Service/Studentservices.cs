using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementWiev.DBfolder;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;

namespace StudentManagementWiev.Service
{
    public class Studentservices : IStudent
    {
        private readonly StudentDb? _context;
        public Studentservices(StudentDb context)
        {
            _context = context;
        }
        public async Task<List<Students>> GetStudents(string? search = null, string? sortby = null)
        {
            List<Students> data = new List<Students>();
            List<Students> sortdata = new List<Students>();
         
            {
                
            }
            if (search == null)
            {
                data = await _context.StudentsWiev.ToListAsync();
            }
            else
            {
            data = await _context.StudentsWiev.Where(s => s.Name.Contains(search)).ToListAsync(); 
            }
            if (!string.IsNullOrEmpty(sortby))
            {
                if (sortby.ToLower() == "age")
                {
                    sortdata = data.OrderBy(s => s.Age).ToList();
                }
                else if (sortby.ToLower() == "name")
                {
                    sortdata = data.OrderBy(s => s.Name).ToList();
                }
            }
            else
            {
                sortdata = data;
            }
            return sortdata;

        }
        public async Task<Students> UbdateStudent(CreateStudentDtos std)
        {
            Students students1 = new Students()
            {
                Name = std.Name,
                Age = std.Age,
                Class=std.Class,
                Gender = std.Gender
            };
            await _context.StudentsWiev.AddAsync(students1);
            await _context.SaveChangesAsync();
            return students1;
        }
        public async Task<Students> UbdateStudent(UpdateStudentDto std,int id)
        {
            var std1 =await _context.StudentsWiev.FindAsync(id);
            if (std.Name != null)
            {
                std1.Name = std.Name;
            }
            if (std.Age != null)
            {
                std1.Age = std.Age;
            }
            if (std.Class != null)
            {
                std1.Class = std.Class;
            }
            if (std.Gender != null)
            {
                std1.Gender = std.Gender;
            }
            std1.CreatedAt = DateTime.UtcNow;
           await _context.SaveChangesAsync();
           return std1;
        }
        public async Task<string> DeleteStudent(int id)
        {
            var Student = await _context.StudentsWiev.FindAsync(id);
            if (Student == null)
            {
                return "something went wrong";
            }
            _context.StudentsWiev.Remove(Student);
            await _context.SaveChangesAsync();
            return "student delete succesfully";
        }
        public async Task<Students> GetById(int id)
        {
            var data=await _context.StudentsWiev.FirstOrDefaultAsync(x => x.Id == id);
            return data;
        }
    }
}
