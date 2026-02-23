using AutoMapper;
using project.Model;
using project.Model.StudentDto;

namespace project.profile
{
    public class StudentMapper:Profile
    {
        public StudentMapper()
        {
            CreateMap<StudentModel, StudentDto>()
                 .ForMember(dest => dest.stid, opt => opt.MapFrom(src => src.id))
                 .ForMember(dest => dest.stname, opt => opt.MapFrom(src => src.name))
                 .ForMember(dest => dest.stemail, opt => opt.MapFrom(src => src.email))
                 .ForMember(dest => dest.stphone, opt => opt.MapFrom(src => src.phone)).ReverseMap();
        }
    }
}
