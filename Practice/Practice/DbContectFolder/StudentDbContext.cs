using Microsoft.EntityFrameworkCore;
using Practice.Model;
using Practice.Model.ModelDtos;

namespace Practice.DbContectFolder
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options):base(options)
        {
            
        }

        public DbSet<StudentModel> studentTable { get; set; }   
    }
}
