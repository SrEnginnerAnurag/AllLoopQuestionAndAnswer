using Microsoft.EntityFrameworkCore;
using PracticeGenericsApiProject.ModelFolder;

namespace PracticeGenericsApiProject.DbContextFolder
{
    public class StudentDbContext:DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options):base(options)
        {
            
        }

        public DbSet<StudentModel> StudentTable { get; set; }   
    }
}
