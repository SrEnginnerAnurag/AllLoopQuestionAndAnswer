using Microsoft.EntityFrameworkCore;
using project.Model;

namespace project.DbContexFolder
{
    public class StudentData : DbContext
    {
        public StudentData(DbContextOptions<StudentData> options) : base(options)
        {
        }
        public DbSet<StudentModel> StudentTable { get; set; }
    }
}
