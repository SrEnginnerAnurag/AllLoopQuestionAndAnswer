using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using project.DbContexFolder;
using project.Model;
using project.Model.StudentDto;
using project.RepositoryFolder.Interfaceservice;

namespace project.RepositoryFolder
{
    public class StudentService:IStudentservice
    {
        private readonly StudentData _studentdata;
        private readonly IMapper _mapper;
        public StudentService( StudentData studentData, IMapper mapper)
        {
            _studentdata = studentData;
            _mapper = mapper;
        }

       

        public async Task<List<StudentModel>> GetStudentData()
        {
            var res = await _studentdata.StudentTable.ToListAsync();
            return res;
        }

        public async Task InsertStudentData(StudentDto studentDto)
        {
            try 
            {
                var res = _mapper.Map<StudentModel>(studentDto);
                await _studentdata.StudentTable.AddAsync(res);
                await _studentdata.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public async Task UpdateStudentData(int Id, StudentDto studentDto)
        {
            try 
            {
                var res = _mapper.Map<StudentModel>(studentDto);
                _studentdata.StudentTable.Update(res);
                await _studentdata.SaveChangesAsync();
            }
            catch (Exception ex)
            { 
                throw new Exception(ex.Message); 
            }

        }
        public async Task DeleteStudentData(int Id)
        {
            var res = await _studentdata.StudentTable.FirstOrDefaultAsync(x => x.id == Id);
            _studentdata.StudentTable.Remove(res);
            await _studentdata.SaveChangesAsync();
        }
    }
}
