using Practice.Model;
using Practice.Model.ModelDtos;

namespace Practice.RepositoryFolder.ServiceFolder
{
    public interface IStudentService
    {
        Task<List<StudentModel>> GetStudentData();
        Task IsertStudent(StudentModelDtos studentModelDtos);
        Task UpdateStudent( int CheckId ,StudentModelDtos studentModelDtos);
        Task DeleteStudent(int CheckId );

    }
}
