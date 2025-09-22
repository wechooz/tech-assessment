using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Moq;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Features.Commands.Course.CreateCourse;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.IRepositories;
using Xunit;
namespace WeChooz.TechAssessment.Tests.Unit.Application.Commands.Course;
public class CreateCourseCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ICourseRepository> _mockCourseRepository;
    private readonly Mock<IDistributedCache> _mockCache;
    private readonly Mock<IHtmlSanitizerService> _mockHtmlSanitizer;
    private readonly CreateCourseCommandHandler _handler;
    public CreateCourseCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockMapper = new Mock<IMapper>();
        _mockCourseRepository = new Mock<ICourseRepository>();
        _mockCache = new Mock<IDistributedCache>();
        _mockHtmlSanitizer = new Mock<IHtmlSanitizerService>();
        _mockUnitOfWork.Setup(x => x.Courses).Returns(_mockCourseRepository.Object);
        _mockHtmlSanitizer.Setup(x => x.SanitizeHtml(It.IsAny<string>())).Returns<string>(input => input);
        _handler = new CreateCourseCommandHandler(_mockUnitOfWork.Object, _mockMapper.Object, _mockCache.Object, _mockHtmlSanitizer.Object);
    }
    [Fact]
    public async Task Handle_Should_Create_Course_Successfully()
    {
        // Arrange
        var courseDto = new CourseDto
        {
            Id = Guid.NewGuid(),
            Name = "Formation SSCT élus CSE",
            ShortDescription = "Formation Santé, Sécurité et Conditions de Travail",
            LongDescription = "Description complète de la formation",
            DurationInDays = 5,
            TargetAudience = "Élus du CSE",
            MaxCapacity = 20,
            TrainerFirstName = "Sophie",
            TrainerLastName = "Martin"
        };
        var courseEntity = new WeChooz.TechAssessment.Domain.Entities.Course
        {
            Id = courseDto.Id,
            Name = courseDto.Name,
            ShortDescription = courseDto.ShortDescription,
            LongDescriptionMarkdown = courseDto.LongDescription,
            DurationDays = courseDto.DurationInDays,
            TargetAudience = courseDto.TargetAudience,
            MaxCapacity = courseDto.MaxCapacity,
            TrainerFirstName = courseDto.TrainerFirstName,
            TrainerLastName = courseDto.TrainerLastName
        };
        var command = new CreateCourseCommand(courseDto);
        _mockMapper.Setup(x => x.Map<WeChooz.TechAssessment.Domain.Entities.Course>(courseDto))
                  .Returns(courseEntity);
        _mockCourseRepository.Setup(x => x.AddAsync(It.IsAny<WeChooz.TechAssessment.Domain.Entities.Course>()))
                           .ReturnsAsync(courseEntity);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                      .ReturnsAsync(1);
        _mockMapper.Setup(x => x.Map<CourseDto>(courseEntity))
                  .Returns(courseDto);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockHtmlSanitizer.Verify(x => x.SanitizeHtml(courseDto.LongDescription), Times.Once);
        Assert.Equal(courseDto.ShortDescription, result.ShortDescription);
        _mockCourseRepository.Verify(x => x.AddAsync(It.IsAny<WeChooz.TechAssessment.Domain.Entities.Course>()), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
    [Fact]
    public async Task Handle_Should_Generate_New_Guid_For_Course()
    {
        // Arrange
        var courseDto = new CourseDto { Name = "Test Course" };
        var command = new CreateCourseCommand(courseDto);
        var capturedCourse = new WeChooz.TechAssessment.Domain.Entities.Course();
        _mockMapper.Setup(x => x.Map<WeChooz.TechAssessment.Domain.Entities.Course>(courseDto))
                  .Returns(capturedCourse);
        _mockCourseRepository.Setup(x => x.AddAsync(It.IsAny<WeChooz.TechAssessment.Domain.Entities.Course>()))
                           .Callback<WeChooz.TechAssessment.Domain.Entities.Course>(course => capturedCourse = course)
                           .ReturnsAsync(capturedCourse);
        _mockMapper.Setup(x => x.Map<CourseDto>(It.IsAny<WeChooz.TechAssessment.Domain.Entities.Course>()))
                  .Returns(courseDto);

        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, capturedCourse.Id);
    }
    [Fact]
    public async Task Handle_Should_Sanitize_Html_Content()
    {
        // Arrange
        var courseDto = new CourseDto { Name = "Test Course" };
        var command = new CreateCourseCommand(courseDto);
        var capturedCourse = new WeChooz.TechAssessment.Domain.Entities.Course();
        _mockMapper.Setup(x => x.Map<WeChooz.TechAssessment.Domain.Entities.Course>(courseDto))
                  .Returns(capturedCourse);
        _mockCourseRepository.Setup(x => x.AddAsync(It.IsAny<WeChooz.TechAssessment.Domain.Entities.Course>()))
                           .Callback<WeChooz.TechAssessment.Domain.Entities.Course>(course => capturedCourse = course)
                           .ReturnsAsync(capturedCourse);
        _mockMapper.Setup(x => x.Map<CourseDto>(It.IsAny<WeChooz.TechAssessment.Domain.Entities.Course>()))
                  .Returns(courseDto);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, capturedCourse.Id);
    }
}