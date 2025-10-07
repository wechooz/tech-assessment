using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.DTOs;

public static class MappingExtensions
{
    public static CourseResponseDto ToDto(this Course course)
    {
        return new CourseResponseDto
        {
            Id = course.Id,
            Name = course.Name,
            ShortDescription = course.ShortDescription,
            LongDescriptionMarkdown = course.LongDescriptionMarkdown,
            DurationDays = course.DurationDays,
            TargetAudience = course.TargetAudience,
            MaxCapacity = course.MaxCapacity,
            TrainerId = course.TrainerId,
            Trainer = course.Trainer?.ToDto(),
            Sessions = course.Sessions?.Select(s => s.ToDto()) ?? new List<SessionResponseDto>()
        };
    }

    public static Course ToEntity(this CourseCreateRequestDto dto)
    {
        return new Course
        {
            Name = dto.Name,
            ShortDescription = dto.ShortDescription,
            LongDescriptionMarkdown = dto.LongDescriptionMarkdown,
            DurationDays = dto.DurationDays,
            TargetAudience = dto.TargetAudience,
            MaxCapacity = dto.MaxCapacity,
            TrainerId = dto.TrainerId
        };
    }

    public static Course ToEntity(this CourseUpdateRequestDto dto)
    {
        return new Course
        {
            Id = dto.Id,
            Name = dto.Name,
            ShortDescription = dto.ShortDescription,
            LongDescriptionMarkdown = dto.LongDescriptionMarkdown,
            DurationDays = dto.DurationDays,
            TargetAudience = dto.TargetAudience,
            MaxCapacity = dto.MaxCapacity,
            TrainerId = dto.TrainerId
        };
    }

    public static SessionResponseDto ToDto(this Session session)
    {
        return new SessionResponseDto
        {
            Id = session.Id,
            CourseId = session.CourseId,
            Course = session.Course?.ToDto(),
            StartDate = session.StartDate,
            Mode = session.Mode,
            Participants = session.Participants?.Select(p => p.ToDto()) ?? new List<ParticipantResponseDto>(),
            AvailableSpots = (session.Course?.MaxCapacity ?? 0) - (session.Participants?.Count ?? 0),
            IsFull = session.Participants?.Count >= (session.Course?.MaxCapacity ?? 0)
        };
    }

    public static Session ToEntity(this SessionCreateRequestDto dto)
    {
        return new Session
        {
            CourseId = dto.CourseId,
            StartDate = dto.StartDate,
            Mode = dto.Mode
        };
    }

    public static Session ToEntity(this SessionUpdateRequestDto dto)
    {
        return new Session
        {
            Id = dto.Id,
            CourseId = dto.CourseId,
            StartDate = dto.StartDate,
            Mode = dto.Mode
        };
    }

    public static ParticipantResponseDto ToDto(this Participant participant)
    {
        return new ParticipantResponseDto
        {
            Id = participant.Id,
            FirstName = participant.FirstName,
            LastName = participant.LastName,
            Email = participant.Email,
            CompanyName = participant.CompanyName,
            Sessions = participant.Sessions?.Select(s => s.ToDto()) ?? new List<SessionResponseDto>()
        };
    }

    public static Participant ToEntity(this ParticipantCreateRequestDto dto)
    {
        return new Participant
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            CompanyName = dto.CompanyName
        };
    }

    public static Participant ToEntity(this ParticipantUpdateRequestDto dto)
    {
        return new Participant
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            CompanyName = dto.CompanyName
        };
    }

    public static TrainerResponseDto ToDto(this Trainer trainer)
    {
        return new TrainerResponseDto
        {
            Id = trainer.Id,
            FirstName = trainer.FirstName,
            LastName = trainer.LastName,
            Courses = trainer.Courses?.Select(c => c.ToDto()) ?? new List<CourseResponseDto>()
        };
    }

    public static Trainer ToEntity(this TrainerCreateRequestDto dto)
    {
        return new Trainer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };
    }

    public static Trainer ToEntity(this TrainerUpdateRequestDto dto)
    {
        return new Trainer
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };
    }
}
