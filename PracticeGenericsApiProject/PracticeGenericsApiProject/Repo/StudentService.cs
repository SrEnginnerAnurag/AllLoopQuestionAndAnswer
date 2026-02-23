using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PracticeGenericsApiProject.DbContextFolder;
using PracticeGenericsApiProject.Repo.ServiceFolder;

namespace PracticeGenericsApiProject.Repo
{
    public class StudentService<TModel , TDto> :IStudentService<TDto> where TModel : class
    {
        private readonly StudentDbContext _studentDbContext;
        private readonly DbSet<TModel> _studentDbsetTable;
        private readonly IMapper _mapper;
        public StudentService(StudentDbContext studentDbContext , IMapper mapper)
        {
            _studentDbContext = studentDbContext;
            _studentDbsetTable = _studentDbContext.Set<TModel>();
            _mapper = mapper;   
        }

        public async Task<List<TDto>> GetStudents()
        {
            var show = await _studentDbsetTable.ToListAsync();
            var MapData = _mapper.Map<List<TDto>>(show);
            return MapData;
        }

        public async Task<TDto> GetById(int id)
        {
            var FindData = await _studentDbsetTable.FindAsync(id);
            if (FindData == null)
            {
                throw new Exception("Your Id is not found. please Give the Correct id.");
            }
            var MapedData = _mapper.Map<TDto>(FindData);
            return MapedData;
        }

        public async Task<TDto> InsertStudentData(TDto dtomodelobject)
        {
            if (dtomodelobject == null)
            {
                throw new Exception("Data is null");
            }
            var ChangeData = _mapper.Map<TModel>(dtomodelobject);
            await _studentDbsetTable.AddAsync(ChangeData);
            var DataChangeDto = _mapper.Map<TDto>(ChangeData);
            await _studentDbContext.SaveChangesAsync();
            return DataChangeDto;
        }

        public async Task<TDto> UpdateStudentData(int Id, TDto dtomodelobject)
        {
            var CheckData = await _studentDbsetTable.FindAsync(Id);
            if (CheckData == null)
            {
                throw new Exception("Your Id is not Found. please give the Correct Id.");
            }
           var ChangedData =  _mapper.Map(dtomodelobject , CheckData);
            _studentDbsetTable.Update(ChangedData);
            var MapedintoDto = _mapper.Map<TDto>(ChangedData);
            await _studentDbContext.SaveChangesAsync();
            return MapedintoDto;
        }
        public async Task<TDto> DeleteStudentData(int Id)
        {
            var FindData = await _studentDbsetTable.FindAsync(Id);
            if (FindData == null)
            {
                throw new Exception("your id is not found, please give the correct Id. ");
            }
             _studentDbsetTable.Remove(FindData);
            var MapintoDto = _mapper.Map<TDto>(FindData);
            await _studentDbContext.SaveChangesAsync();
            return MapintoDto;
           
        }



    }
}
