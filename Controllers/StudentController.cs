using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;
using StudentManagementWiev.Service;
using System.Runtime.InteropServices;

namespace StudentManagementWiev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        public readonly StudentService _StudentServices;
        public StudentController(StudentService studentServices)
        {
            _StudentServices = studentServices;
        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> Get(string? search = null, string? sortby = null)
        {
          var data=await _StudentServices.GetStudents(search,sortby);
         
            return Ok(data);
        }

        [HttpPost("AddStudent")]
        public async Task<ActionResult<Student>> Create(CreateStudentDtos createStudentDtos)
        {
                var data = await _StudentServices.CreateStudent(createStudentDtos);
            return Ok(data);

        }
        [HttpPatch("Update")]
        public async Task<ActionResult<Student>> Update(UpdateStudentDto updateStudentDto,int id)
        {
            try
            {
                var data = await _StudentServices.UpdateStudent(updateStudentDto,id);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }
        [HttpDelete("delete")]
        public async Task<ActionResult<string>> Delete(int id)
        {
         var message=await _StudentServices.DeleteStudent(id);
         return Ok($"{message}");
        }
        [HttpGet("GetById")]
        public async Task<ActionResult<string>> GetById(int id)
        {
         var data=await _StudentServices.GetById(id);
            if(data == null)
            {
                return NotFound("student not found");
            }
         return Ok(data);
        }

    }
}
