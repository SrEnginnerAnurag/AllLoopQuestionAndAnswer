
using Microsoft.EntityFrameworkCore;
using PracticeGenericsApiProject.DbContextFolder;
using PracticeGenericsApiProject.DotsFolder;
using PracticeGenericsApiProject.ModelFolder;
using PracticeGenericsApiProject.Profile_Folder;
using PracticeGenericsApiProject.Repo;
using PracticeGenericsApiProject.Repo.ServiceFolder;

namespace PracticeGenericsApiProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddDbContext<StudentDbContext>(res=> 
            {
                res.UseSqlServer(builder.Configuration.GetConnectionString("dbcs"));
            });

            builder.Services.AddAutoMapper(typeof(StudentMapper));
            builder.Services.AddScoped(typeof(IStudentService<StudentDto>), typeof(StudentService<StudentModel, StudentDto>));



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
