using AutoMapper;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Moq;
using System.Linq.Expressions;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Mapping;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Domain.Exceptions;
using WeChooz.TechAssessment.Infrastructure.Repositories.Command;
using WeChooz.TechAssessment.Infrastructure.Repositories.Query;
using Xunit;

namespace WeChooz.TechAssessment.Tests.Services
{
    public class CourseServiceTests
    {
        private readonly Mock<ICourseCommandRepository> _commandRepoMock;
        private readonly Mock<ICourseQueryRepository> _queryRepoMock;
        private readonly IMapper _mapper;
        private readonly CourseService _service;

        public CourseServiceTests()
        {
            _commandRepoMock = new Mock<ICourseCommandRepository>();
            _queryRepoMock = new Mock<ICourseQueryRepository>();
            MappingProfile mappingProfile = new MappingProfile();
            var configuration = new MapperConfiguration(cfg => cfg.AddProfile(mappingProfile));
            //_mapper = new Mapper(configuration);
            _mapper = configuration.CreateMapper();
            _service = new CourseService(_commandRepoMock.Object, _queryRepoMock.Object, _mapper);
        }

        [Fact]
        public async Task GetAll_GivenTwoCourses_WhenGetAll_ThenReturnTwoCourses()
        {
            // Arrange
            var courses = new List<Course>
            {
                new() { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident },
                new() { Id = 2, Name = "Formation Vote electronique", TargetPopulation = TargetAudience.Elected }
            };

            _queryRepoMock.Setup(
                r => r.GetAllAsync(
                    It.IsAny<Expression<Func<Course, bool>>>()))
                .ReturnsAsync(courses);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("Formation CSE", result.First().Name);
            Assert.Equal(TargetAudience.CsePresident, result.First().TargetPopulation);
            Assert.Equal(TargetAudience.Elected, result.ElementAt(1).TargetPopulation);
        }

        [Fact]
        public async Task GetAll_WhenRepositoryGetAllThrows_ThenThrow()
        {
            // Arrange
            _queryRepoMock.Setup(
                r => r.GetAllAsync(
                    It.IsAny<Expression<Func<Course, bool>>>()))
                .ThrowsAsync(new Exception());

            // Act-Assert
            await Assert.ThrowsAsync<Exception>(_service.GetAllAsync);
        }

        [Fact]
        public async Task GetById_WhenGetByInexistantId_ThenThrowNotFound()
        {
            // Arrange
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(null as Course);

            // Act-Assert
            await Assert.ThrowsAsync<NotFoundException>(async () => await _service.GetByIdAsync(1));
        }

        [Fact]
        public async Task GetById_WhenRepositoryGetByIdThrows_ThenThrow()
        {
            // Arrange
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ThrowsAsync(new Exception());

            // Act-Assert
            await Assert.ThrowsAsync<Exception>(async () => await _service.GetByIdAsync(1));
        }


        [Fact]
        public async Task GetById_GivenOneCourse_WhenGetByExistingId_ThenReturnCourseDto()
        {
            // Arrange
            var course = new Course { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident };
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(course);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<CourseDto>(result);
            Assert.Equal("Formation CSE", result.Name);
            Assert.Equal(TargetAudience.CsePresident, result.TargetPopulation);
        }

        [Fact]
        public async Task Create_WhenGetByExistantId_ThenThrowDuplicate()
        {
            // Arrange
            var existing = new Course { Id = 2, Name = "Formation Vote electronique", TargetPopulation = TargetAudience.Elected };
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(existing);

            // Act-Assert
            await Assert.ThrowsAsync<DuplicateItemException>(
                async () => await _service.CreateAsync(new CourseDto() { Id = 1 }));
        }

        [Fact]
        public async Task Create_WhenRepositoryAddThrows_ThenThrow()
        {
            // Arrange
            _commandRepoMock.Setup(
                r => r.AddAsync(
                    It.IsAny<Course>()))
                .ThrowsAsync(new Exception());
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(null as Course);

            // Act-Assert
            await Assert.ThrowsAsync<Exception>(
                async () => await _service.CreateAsync(new CourseDto() { Id = 1 }));
        }

        [Fact]
        public async Task Create_WhenRepositoryAddSuccess_ThenReturnCourseDto()
        {
            // Arrange
            var course = new CourseDto { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident };
            _commandRepoMock.Setup(
                r => r.AddAsync(
                    It.IsAny<Course>()))
                .Returns(Task.CompletedTask);
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(null as Course);

            // Act
            var result = await _service.CreateAsync(course);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<CourseDto>(result);
            Assert.Equal("Formation CSE", result.Name);
            Assert.Equal(TargetAudience.CsePresident, result.TargetPopulation);
        }

        [Fact]
        public async Task Update_WhenGetByInexistantId_ThenThrowNotFound()
        {
            // Arrange
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(null as Course);

            // Act-Assert
            await Assert.ThrowsAsync<NotFoundException>(async () => await _service.UpdateAsync(new CourseDto() { Id = 1 }));
        }

        [Fact]
        public async Task Update_WhenRepositoryUpdateThrows_ThenThrow()
        {
            // Arrange
            _commandRepoMock.Setup(
                r => r.Update(
                    It.IsAny<Course>()))
                .ThrowsAsync(new Exception());
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(new Course() { Id = 1 });

            // Act-Assert
            await Assert.ThrowsAsync<Exception>(async () => await _service.UpdateAsync(new CourseDto() { Id = 1 }));
        }

        [Fact]
        public async Task Update_WhenRepositoryUpdateSuccess_ThenCompleted()
        {
            // Arrange
            _commandRepoMock.Setup(
                r => r.Update(
                    It.IsAny<Course>()))
                 .Returns(Task.CompletedTask);
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(new Course() { Id = 1 });

            // Act-Assert
           await _service.UpdateAsync(new CourseDto() { Id = 1 });
        }

        [Fact]
        public async Task Delete_WhenGetByInexistantId_ThenThrowNotFound()
        {
            // Arrange
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(null as Course);

            // Act-Assert
            await Assert.ThrowsAsync<NotFoundException>(async () => await _service.DeleteAsync(1));
        }

        [Fact]
        public async Task Delete_WhenRepositoryDeleteThrows_ThenThrow()
        {
            // Arrange
            _commandRepoMock.Setup(
                r => r.Remove(
                    It.IsAny<Course>()))
                .ThrowsAsync(new Exception());
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(new Course() { Id = 1 });

            // Act-Assert
            await Assert.ThrowsAsync<Exception>(async () => await _service.DeleteAsync(1));
        }

        [Fact]
        public async Task Delete_WhenRepositoryRemoveSuccess_ThenCompleted()
        {
            // Arrange
            _commandRepoMock.Setup(
                r => r.Remove(
                    It.IsAny<Course>()))
                 .Returns(Task.CompletedTask);
            _queryRepoMock.Setup(
                r => r.GetByIdAsync(
                    It.IsAny<int>()))
                .ReturnsAsync(new Course() { Id = 1 });

            // Act-Assert
            await _service.DeleteAsync(1);
        }
    }
}
