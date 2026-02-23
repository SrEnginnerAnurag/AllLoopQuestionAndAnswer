using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticeGenericsApiProject.DotsFolder;
using PracticeGenericsApiProject.Repo.ServiceFolder;

namespace PracticeGenericsApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService<StudentDto> _studentService;
        public StudentController(IStudentService<StudentDto> studentService)
        {
            _studentService = studentService;   
        }

        [HttpGet]
        public async Task<IActionResult> GetallData()
        {
            var ShowData = await _studentService.GetStudents();
            return Ok(ShowData);    
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetstudentId(int id) 
        {
            var ShowData = await _studentService.GetById(id);
            return Ok(ShowData);
        }

        [HttpPost]
        public async Task<IActionResult> InsertData(StudentDto studentDto)
        {
            var PrintData = await _studentService.InsertStudentData(studentDto);
            return Ok(PrintData);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateData(int Id, StudentDto studentDto)
        {
            var UpdatedData = await _studentService.UpdateStudentData(Id , studentDto);
            return Ok(UpdatedData);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteData(int id)
        {
            var DeleteData = await _studentService.DeleteStudentData(id);
            return Ok(DeleteData);
        }


    }
}
