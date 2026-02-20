using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementWiev.Dtos;
using StudentManagementWiev.Model;
using StudentManagementWiev.Service;

namespace StudentManagementWiev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        public readonly SubjectService _subjectService;
        public SubjectController(SubjectService subjectService)
        {
            _subjectService = subjectService;
        }
        [HttpGet("subject")]
        public async Task<ActionResult<List<Student>>> Get()
        {
            var data = await _subjectService.GetSubjects();

            return Ok(data);
        }

        [HttpPost("AddStudent")]
        public async Task<ActionResult<Student>> Create(CreateSubjectDto createSubjectDtos)
        {
            var data = await _subjectService.CreateSubject(createSubjectDtos);
            return Ok(data);
        }
        [HttpPatch("Update")]
        public async Task<ActionResult<Student>> Update(UpdateSubjectDto updateSubjectDto, int id)
        {
                var data = await _subjectService.UpdateSubject (updateSubjectDto, id);
                return Ok(data);
        }
        [HttpDelete("delete")]
        public async Task<ActionResult<string>> Delete(int id)
        {
            var message = await _subjectService.DeleteSubject(id);
            return Ok($"{message}");
        }
        [HttpGet("GetById")]
        public async Task<ActionResult<string>> GetById(int id)
        {
            var data = await _subjectService.GetById(id);
         
            return Ok(data);
        }
    }
}
