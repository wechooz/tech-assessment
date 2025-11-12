using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;
using WeChooz.TechAssessment.Infrastructure.Repositories.Query;

namespace WeChooz.TechAssessment.Tests.Repositories.Query
{
    public class CourseQueryRepositoryTests
    {
        private readonly TrainingContext _trainingContext;
        private readonly CourseQueryRepository _repository;
        private readonly Mock<ILogger<QueryRepository<Course>>> _logger;

        public CourseQueryRepositoryTests()
        {
            _logger = new Mock<ILogger<QueryRepository<Course>>>();
            var options = new DbContextOptionsBuilder<TrainingContext>()
                .UseInMemoryDatabase("formation")
                .Options;
            _trainingContext = new TrainingContext(options);
            _repository = new CourseQueryRepository(_trainingContext, _logger.Object);
        }

        [Fact]
        public async Task TestGetAll()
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
            await _trainingContext.Courses.AddAsync(course);
            _trainingContext.SaveChanges();

            var result = await _repository.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("Formation Vote electronique", _trainingContext.Courses.First().Name);
        }
    }
}
