using AutoMapper;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Mapping
{
    /// <summary>
    /// AutoMapper profile for DTO/DomainEntity conversion
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDto>().ReverseMap();
            CreateMap<Session, SessionDto>()
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Name))
                .ForMember(dest => dest.RemainingSeats, opt => opt.MapFrom(src => src.Course.MaxCapacity - src.Participants.Count))
                .ReverseMap();
            CreateMap<Participant, ParticipantDto>().ReverseMap();
        }
    }
}
