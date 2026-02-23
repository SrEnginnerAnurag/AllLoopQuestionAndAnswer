using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Practice.Model.ModelDtos;
using Practice.RepositoryFolder.ServiceFolder;

namespace Practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var res = await _studentService.GetStudentData();
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> post(StudentModelDtos studentModelDtos ) 
        {
           await _studentService.IsertStudent(studentModelDtos);
            return Ok();
        }

        [HttpPut]

        public async Task<IActionResult> put( int checkId ,StudentModelDtos studentModelDtos) 
        {
            await _studentService.UpdateStudent(checkId,studentModelDtos);
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int checkId) 
        {
            await _studentService.DeleteStudent(checkId);
            return Ok();
        }
        
    }
}
