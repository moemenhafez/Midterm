using AutoMapper;
using UMS.BLLMidterm.DTOs;
using UMS.DALmidterm.Models;

namespace UMS.BLLMidterm.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegistrationRequestDto, Registration>(MemberList.Source)
                .ForMember(x => x.StudentId, options => options.MapFrom(x => x.studentId))
                .ForMember(x => x.CourseId, options => options.MapFrom(x => x.courseId))
                .ForMember(x => x.semesterId, options => options.MapFrom(x => x.semesterId));

            CreateMap<Registration, RegistrationResponseDto>()
                .ForMember(x => x.SemesterId, options => options.MapFrom(x => x.semesterId))
                .ForMember(x => x.StudentName, options =>
                    options.MapFrom(x => x.Student.FirstName + " " + x.Student.LastName))
                .ForMember(x => x.CourseName, options => options.MapFrom(x => x.Course.CourseName))
                .ForMember(x => x.SemesterName, options => options.MapFrom(x => x.Semester.SemesterName));
        }
    }
}
