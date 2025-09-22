using AutoMapper;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.DTOs.Authentication;
using WeChooz.TechAssessment.Domain.Entities;
namespace WeChooz.TechAssessment.Application.Mappings;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.LongDescription, opt => opt.MapFrom(src => src.LongDescriptionMarkdown))
            .ForMember(dest => dest.DurationInDays, opt => opt.MapFrom(src => src.DurationDays))
            .ReverseMap()
            .ForMember(dest => dest.LongDescriptionMarkdown, opt => opt.MapFrom(src => src.LongDescription))
            .ForMember(dest => dest.DurationDays, opt => opt.MapFrom(src => src.DurationInDays));
        CreateMap<Session, SessionDto>()
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Name))
            .ForMember(dest => dest.ParticipantCount, opt => opt.MapFrom(src => src.Participants.Count))
            .ForMember(dest => dest.RemainingCapacity, opt => opt.MapFrom(src => src.Course.MaxCapacity - src.Participants.Count))
            .ForMember(dest => dest.CourseShortDescription, opt => opt.MapFrom(src => src.Course.ShortDescription))
            .ForMember(dest => dest.CourseLongDescription, opt => opt.MapFrom(src => src.Course.LongDescriptionMarkdown))
            .ForMember(dest => dest.CourseTargetAudience, opt => opt.MapFrom(src => src.Course.TargetAudience))
            .ForMember(dest => dest.CourseDurationInDays, opt => opt.MapFrom(src => src.Course.DurationDays))
            .ForMember(dest => dest.CourseTrainerFirstName, opt => opt.MapFrom(src => src.Course.TrainerFirstName))
            .ForMember(dest => dest.CourseTrainerLastName, opt => opt.MapFrom(src => src.Course.TrainerLastName))
            .ReverseMap()
            .ForMember(dest => dest.Course, opt => opt.Ignore())
            .ForMember(dest => dest.Participants, opt => opt.Ignore())
            .ForMember(dest => dest.SessionParticipants, opt => opt.Ignore());
        CreateMap<Participant, ParticipantDto>()
            .ForMember(dest => dest.SessionId, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(dest => dest.Sessions, opt => opt.Ignore())
            .ForMember(dest => dest.SessionParticipants, opt => opt.Ignore());
        CreateMap<ApplicationUser, UserDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.UserName))
            .ForMember(dest => dest.LastName, opt => opt.Ignore())
            .ForMember(dest => dest.Role, opt => opt.Ignore());
    }
}