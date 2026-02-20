using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;
using StudentManagementWiev.Service;

namespace StudentManagementWiev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentGradeController : ControllerBase
    {
        public readonly StudentGradeService _studentGradeService;
        public StudentGradeController(StudentGradeService studentGradeService)
        {
            _studentGradeService = studentGradeService;
        }
        [HttpGet("Getgrads")]
     public async Task<ActionResult<List<StudentGrade>>> GetGrade()
        {
            var data=await _studentGradeService.GetStudentGrade();
            return Ok(data);
        }
        [HttpPost("PutGrade")]
    public async Task<ActionResult> CreadeGrade(CreateStudentGradeDto createStudentGradeDto)
        {
            var data=_studentGradeService.CreateStudentGrade(createStudentGradeDto);
            return Ok(data);
        }
        [HttpDelete("deleteGrade")]
    public async Task<ActionResult> DeleteGrade(int id)
        {
            var data=_studentGradeService.DeleteStudentaGrade(id);
            return Ok(data);
        }


    }
}
