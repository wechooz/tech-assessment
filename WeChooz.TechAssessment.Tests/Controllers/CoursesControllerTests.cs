using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;
using WeChooz.TechAssessment.Application.Contracts;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Domain.Exceptions;
using WeChooz.TechAssessment.Web.Controllers;

namespace WeChooz.TechAssessment.Tests.Controllers
{
    public class CoursesControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly CoursesController _controller;
        private readonly Mock<ICourseService> _coursServiceMock;

        public CoursesControllerTests()
        {
            _coursServiceMock = new Mock<ICourseService>();
            _controller = new CoursesController(_coursServiceMock.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_WhenNoCourses_ThenNoContent()
        {
            // Arrange
            _coursServiceMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<CourseDto>());

            // Act
            var response = await _controller.GetAll();

            // Assert
            NoContentResult noContentResult = Assert.IsType<NoContentResult>(response.Result    );
            Assert.Equal(204, noContentResult.StatusCode);
        }

        [Fact]
        public async Task GetAll_WhenCoursesExist_ThenOk()
        {
            // Arrange
            var courses = new List<CourseDto>
            {
                new() { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident },
                new() { Id = 2, Name = "Formation Vote electronique", TargetPopulation = TargetAudience.Elected }
            };
            _coursServiceMock.Setup(r => r.GetAllAsync()).ReturnsAsync(courses);

            // Act
            var response = await _controller.GetAll();

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(200, okResult.StatusCode);
            var value = Assert.IsType<IEnumerable<CourseDto>>(okResult.Value, exactMatch: false);
            Assert.Equal(2, value.Count());
            Assert.Equal("Formation CSE", value.First().Name);
        }

        #endregion

        #region GetById

        [Fact]
        public async Task GetById_WhenCourseDoesNotExist_ThenNotFound()
        {
            // Arrange
            _coursServiceMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).Throws(new NotFoundException("Not found!"));

            // Act
            var response = await _controller.GetById(1);

            // Assert
            NotFoundObjectResult notFoundResult = Assert.IsType<NotFoundObjectResult>(response.Result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task GetById_WhenCourseExists_ThenOk()
        {
            // Arrange
            var course = new CourseDto { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident };
            _coursServiceMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(course);

            // Act
            var response = await _controller.GetById(1);

            // Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(200, okResult.StatusCode);
            var value = Assert.IsType<CourseDto>(okResult.Value, exactMatch: false);
            Assert.Equal("Formation CSE", value.Name);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_WhenCourseExists_ThenConflict()
        {
            // Arrange
            _coursServiceMock.Setup(r => r.CreateAsync(It.IsAny<CourseDto>())).Throws(new DuplicateItemException("Already exists!"));

            // Act
            var response = await _controller.Create(new CourseDto() { Id = 1 });

            // Assert
            ConflictObjectResult conflictResult = Assert.IsType<ConflictObjectResult>(response.Result);
            Assert.Equal(409, conflictResult.StatusCode);
        }

        [Fact]
        public async Task Create_WhenCourseDoesNotExist_AndCourseCreated_ThenOk()
        {
            // Arrange
            var course = new CourseDto { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident };
            _coursServiceMock.Setup(r => r.CreateAsync(It.IsAny<CourseDto>())).ReturnsAsync(course);

            // Act
            var response = await _controller.Create(new CourseDto() { Id = 1 });

            // Assert
            CreatedAtActionResult okResult = Assert.IsType<CreatedAtActionResult>(response.Result);
            Assert.Equal(201, okResult.StatusCode);
            var value = Assert.IsType<CourseDto>(okResult.Value, exactMatch: false);
            Assert.Equal(1, value.Id);
            Assert.Equal("Formation CSE", value.Name);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_WhenCourseDoesNotExist_ThenNotFound()
        {
            // Arrange
            _coursServiceMock.Setup(r => r.UpdateAsync(It.IsAny<CourseDto>())).Throws(new NotFoundException("Not found!"));

            // Act
            var response = await _controller.Update(1,new CourseDto() { Id = 1 });

            // Assert
            NotFoundObjectResult notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task Update_WhenCourseExists_AndCourseUpdated_ThenOk()
        {
            // Arrange
            var course = new CourseDto { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident };
            _coursServiceMock.Setup(r => r.UpdateAsync(It.IsAny<CourseDto>())).Returns(Task.CompletedTask);

            // Act
            var response = await _controller.Update(1, new CourseDto() { Id = 1 });

            // Assert
            OkResult okResult = Assert.IsType<OkResult>(response);
            Assert.Equal(200, okResult.StatusCode);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_WhenCourseDoesNotExist_ThenNotFound()
        {
            // Arrange
            _coursServiceMock.Setup(r => r.DeleteAsync(It.IsAny<int>())).Throws(new NotFoundException("Not found!"));

            // Act
            var response = await _controller.Delete(1);

            // Assert
            NotFoundObjectResult notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task Delete_WhenCourseExists_AndCourseDeleted_ThenOk()
        {
            // Arrange
            var course = new CourseDto { Id = 1, Name = "Formation CSE", TargetPopulation = TargetAudience.CsePresident };
            _coursServiceMock.Setup(r => r.DeleteAsync(It.IsAny<int>())).Returns(Task.CompletedTask);

            // Act
            var response = await _controller.Delete(1);

            // Assert
            OkResult okResult = Assert.IsType<OkResult>(response);
            Assert.Equal(200, okResult.StatusCode);
        }

        #endregion

    }
}
