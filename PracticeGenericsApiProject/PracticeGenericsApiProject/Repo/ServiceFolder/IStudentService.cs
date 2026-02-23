namespace PracticeGenericsApiProject.Repo.ServiceFolder
{
    public interface IStudentService<T>
    {
        Task<List<T>> GetStudents();
        Task<T> GetById(int id);
        Task<T> InsertStudentData(T dtomodelobject);
        Task<T> UpdateStudentData(int Id , T dtomodelobject);
        Task<T> DeleteStudentData(int Id);  

    }
}
