using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using project.Model.StudentDto;
using project.RepositoryFolder.Interfaceservice;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentservice _studentservice;
        public StudentController(IStudentservice studentservice)
        {
            _studentservice = studentservice;
        }

        [HttpGet]
        public async Task<IActionResult> getdata() 
        {
            var res = await _studentservice.GetStudentData();
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> InsertData(StudentDto studentDto) 
        {
            await _studentservice.InsertStudentData(studentDto);
            return Ok("Post Successfully.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateData(int Id, StudentDto studentDto)
        {
            await _studentservice.UpdateStudentData(Id, studentDto);
            return Ok("Update Successfully.");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteData(int Id) 
        {
            await _studentservice.DeleteStudentData(Id);
            return Ok("Delete Successfully.");
        }
    }
}
