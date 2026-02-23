using project.Model;
using project.Model.StudentDto;

namespace project.RepositoryFolder.Interfaceservice
{
    public interface IStudentservice
    {
        Task<List<StudentModel>> GetStudentData();
        Task InsertStudentData(StudentDto studentDto);
        Task UpdateStudentData( int Id , StudentDto studentDto);
        Task DeleteStudentData(int Id);
    }
}
