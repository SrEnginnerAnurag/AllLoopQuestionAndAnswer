using AutoMapper;
using Practice.Model;
using Practice.Model.ModelDtos;

namespace Practice.MapperProfile
{
    public class StudentMapper:Profile
    {
        public StudentMapper()
        {
            CreateMap<StudentModel, StudentModelDtos>()
                .ForMember(dest => dest.Stid, act => act.MapFrom(src => src.id))
               .ForMember(dest => dest.StName, act => act.MapFrom(src => src.Name))
               .ForMember(dest => dest.StAddress, act => act.MapFrom(src => src.Address))
               .ForMember(dest => dest.StPhoneNumber, act => act.MapFrom(src => src.PhoneNumber)).ReverseMap();
        }
    }
}
