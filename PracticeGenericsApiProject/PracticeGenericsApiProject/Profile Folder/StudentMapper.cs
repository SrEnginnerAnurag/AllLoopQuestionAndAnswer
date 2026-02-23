using AutoMapper;
using PracticeGenericsApiProject.DotsFolder;
using PracticeGenericsApiProject.ModelFolder;

namespace PracticeGenericsApiProject.Profile_Folder
{
    public class StudentMapper:Profile
    {
        public StudentMapper()
        {
            CreateMap<StudentModel , StudentDto>()
                .ForMember(d=>d.SId, a=>a.MapFrom(s=>s.Id))
                .ForMember(d=>d.SName, a=>a.MapFrom(s=>s.Name))
                .ForMember(d=>d.SAddress, a=>a.MapFrom(s=>s.Address))
                .ForMember(d=>d.SPhonenumber, a=>a.MapFrom(s=>s.Phonenumber)).ReverseMap();
        }
    }
}
