using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;
using WeChooz.TechAssessment.Infrastructure.Repositories.Command;
using Xunit;

namespace WeChooz.TechAssessment.Tests.Repositories.Command
{
    public class CourseCommandRepositoryTests
    {
        private readonly TrainingContext _trainingContext;
        private readonly CourseCommandRepository _repository;
        private readonly Mock<ILogger<CommandRepository<Course>>> _logger;

        public CourseCommandRepositoryTests()
        {
            _logger = new Mock<ILogger<CommandRepository<Course>>>();
            var options = new DbContextOptionsBuilder<TrainingContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _trainingContext = new TrainingContext(options);
            _repository = new CourseCommandRepository(_trainingContext, _logger.Object);
        }

        #region AddAsync

        [Fact]
        public async Task AddAsync_WhenValidCourse_ThenAddCourseToDatabase()
        {
            var course = new Course { 
                Name = "Formation Vote electronique",
                ShortDescription = "Formation Vote electronique",
                LongDescription = "Cours de formation en vote electronique pour...",
                TargetPopulation = Domain.Enums.TargetAudience.Elected,
                TrainerFullName = "Le meilleur formateur",
                MaxCapacity = 100,
                DurationDays = 3
            };

            await _repository.AddAsync(course);

            Assert.Equal(1, _trainingContext.Courses.Count());
            Assert.Equal("Formation Vote electronique", _trainingContext.Courses.First().Name);
            Assert.Equal(100, _trainingContext.Courses.First().MaxCapacity);
        }

        [Fact]
        public async Task AddAsync_WhenCourseDuplicate_ThenThrow()
        {
            // Arrange : ajout d'un cours avec Id fixe pour provoquer une exception de doublon
            var course = new Course
            {
                Id = 1,
                Name = "Formation Vote electronique",
                ShortDescription = "Formation Vote electronique",
                LongDescription = "Cours de formation en vote electronique pour...",
                TargetPopulation = Domain.Enums.TargetAudience.Elected,
                TrainerFullName = "Le meilleur formateur",
                MaxCapacity = 100,
                DurationDays = 3
            };

            await _trainingContext.Courses.AddAsync(course);
            await _trainingContext.SaveChangesAsync();


            var courseDuplicate = new Course
            {
                Id = 1,
                Name = "Formation Vote electronique",
                ShortDescription = "Formation Vote electronique",
                LongDescription = "Cours de formation en vote electronique pour...",
                TargetPopulation = Domain.Enums.TargetAudience.Elected,
                TrainerFullName = "Le meilleur formateur",
                MaxCapacity = 100,
                DurationDays = 3
            };

            // Act-Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _repository.AddAsync(courseDuplicate));
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_GivenExistingCourse_WhenNewCourseValid_ThenUpdateInDatabase()
        {
            var course = new Course
            {
                Id = 1,
                Name = "Formation Vote electronique",
                ShortDescription = "Formation Vote electronique",
                LongDescription = "Cours de formation en vote electronique pour...",
                TargetPopulation = TargetAudience.Elected,
                TrainerFullName = "Le meilleur formateur",
                MaxCapacity = 100,
                DurationDays = 3
            };

            _trainingContext.Courses.Add(course);
            await _trainingContext.SaveChangesAsync();

            _trainingContext.ChangeTracker.Clear();

            var courseUpdate = new Course
            {
                Id = 1,
                Name = "Formation BDESE",
                ShortDescription = "Formation BDESE",
                LongDescription = "Cours de formation en base de donnees economiques, sociales...",
                TargetPopulation = TargetAudience.CsePresident,
                TrainerFullName = "L'autre formateur",
                MaxCapacity = 25,
                DurationDays = 1
            };

            // Act
            await _repository.Update(courseUpdate);

            // Assert
            Assert.Equal(1, _trainingContext.Courses.Count());
            Assert.Equal("Formation BDESE", _trainingContext.Courses.First().Name);
            Assert.Equal(25, _trainingContext.Courses.First().MaxCapacity);
            Assert.Equal(TargetAudience.CsePresident, _trainingContext.Courses.First().TargetPopulation);
        }
        
        [Fact]
        public async Task Update_WhenCourseDoesNotExist_ShouldThrow()
        {
            var course = new Course
            {
                Id = 1,
                Name = "Formation Vote electronique",
                ShortDescription = "Formation Vote electronique",
                LongDescription = "Cours de formation en vote electronique pour...",
                TargetPopulation = Domain.Enums.TargetAudience.Elected,
                TrainerFullName = "Le meilleur formateur",
                MaxCapacity = 100,
                DurationDays = 3
            };

            _trainingContext.Courses.Add(course);
            await _trainingContext.SaveChangesAsync();

            var courseUpdate = new Course
            {
                Id = 2,
                Name = "Formation BDESE",
                ShortDescription = "Formation BDESE",
                LongDescription = "Cours de formation en base de donnees economiques, sociales...",
                TargetPopulation = Domain.Enums.TargetAudience.Elected,
                TrainerFullName = "Le meilleur formateur",
                MaxCapacity = 300,
                DurationDays = 5
            };

            // Act-Assert
            // Attempte to update or delete an entity that does not exist in the store 
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => _repository.Update(courseUpdate));
        }

        #endregion
    }
}
