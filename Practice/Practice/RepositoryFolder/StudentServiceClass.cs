using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Practice.DbContectFolder;
using Practice.Model;
using Practice.Model.ModelDtos;
using Practice.RepositoryFolder.ServiceFolder;

namespace Practice.RepositoryFolder
{
    public class StudentServiceClass:IStudentService
    {
        private readonly StudentDbContext _StudentDbContext;
        private readonly IMapper _Mapper;

        public StudentServiceClass(StudentDbContext studentDbContext , IMapper mapper)
        {
            _StudentDbContext = studentDbContext;
            _Mapper = mapper;   
        }

        public async Task DeleteStudent(int CheckId)
        {
            try
            {
                var res = await _StudentDbContext.studentTable.FirstOrDefaultAsync(x=> x.id==CheckId);
                _StudentDbContext.studentTable.Remove(res);
                await _StudentDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Your Id is noyt found.");
            }
        }

        public async Task<List<StudentModel>> GetStudentData()
        {
          var result = await _StudentDbContext.studentTable.ToListAsync();
            var map = _Mapper.Map<List<StudentModel>>(result);
            await _StudentDbContext.SaveChangesAsync();
            return result;
        }

        public async Task IsertStudent(StudentModelDtos studentModelDtos)
        {
            try
            {
                var res = _Mapper.Map<StudentModel>(studentModelDtos);
                var  add = await _StudentDbContext.studentTable.AddAsync(res);
                await _StudentDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("We can not insert the Data.");
            }
        }

        public async Task UpdateStudent(int CheckId, StudentModelDtos studentModelDtos)
        {
            try
            {
                var res = await _StudentDbContext.studentTable.FirstOrDefaultAsync( x=> x.id == CheckId);
                res.id = studentModelDtos.Stid;
                res.Name = studentModelDtos.StName;
                res.Address = studentModelDtos.StAddress;
                res.PhoneNumber = studentModelDtos.StPhoneNumber;   

                await _StudentDbContext.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                throw new Exception("ID is not Found.");
            }
        }
    }
}
