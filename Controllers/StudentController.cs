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
        public readonly Studentservices _StudentServices;
        public StudentController(Studentservices studentServices)
        {
            _StudentServices = studentServices;
        }
        [HttpGet]
        public async Task<ActionResult<List<Students>>> Get(string? search = null, string? sortby = null)
        {
          var data=await _StudentServices.GetStudents(search,sortby);
            if (data == null)
            {
                return NotFound("students datas not found ");
            }
            return Ok(data);
        }

        [HttpPost("AddStudent")]
        public async Task<ActionResult<Students>> Create(CreateStudentDtos std1)
        {
            var data =await _StudentServices.UbdateStudent(std1);
            return Ok(data);

        }
        [HttpPatch("Update")]
        public async Task<ActionResult<Students>> Update(UpdateStudentDto std1,int id)
        {
            var data = await _StudentServices.UbdateStudent(std1,id);
            return Ok(data);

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
