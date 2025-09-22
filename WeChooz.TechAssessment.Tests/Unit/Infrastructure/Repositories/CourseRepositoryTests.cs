using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Persistance;
using WeChooz.TechAssessment.Infrastructure.Repositories;
using Xunit;
namespace WeChooz.TechAssessment.Tests.Unit.Infrastructure.Repositories;
public class CourseRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly CourseRepository _repository;
    public CourseRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);
        _repository = new CourseRepository(_context);
    }
    [Fact]
    public async Task GetByIdAsync_Should_Return_Course_When_Exists()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var course = new Course
        {
            Id = courseId,
            Name = "Formation SSCT",
            ShortDescription = "Test description",
            LongDescriptionMarkdown = "Test markdown",
            DurationDays = 5,
            TargetAudience = "Élus du CSE",
            MaxCapacity = 20,
            TrainerFirstName = "Sophie",
            TrainerLastName = "Martin"
        };
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(courseId);

        Assert.NotNull(result);
        Assert.Equal(courseId, result.Id);
        Assert.Equal("Formation SSCT", result.Name);
    }
    [Fact]
    public async Task GetByIdAsync_Should_Return_Null_When_Not_Exists()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(nonExistentId);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    public async Task GetAllAsync_Should_Return_All_Courses()
    {
        // Arrange
        var courses = new List<Course>
        {
            new() { Id = Guid.NewGuid(), Name = "Course 1", ShortDescription = "Desc 1", LongDescriptionMarkdown = "MD 1", DurationDays = 2, TargetAudience = "Élus", MaxCapacity = 10, TrainerFirstName = "John", TrainerLastName = "Doe" },
            new() { Id = Guid.NewGuid(), Name = "Course 2", ShortDescription = "Desc 2", LongDescriptionMarkdown = "MD 2", DurationDays = 3, TargetAudience = "Président", MaxCapacity = 15, TrainerFirstName = "Jane", TrainerLastName = "Smith" }
        };
        _context.Courses.AddRange(courses);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        Assert.Equal(2, result.Count());
        Assert.Contains(result, c => c.Name == "Course 1");
        Assert.Contains(result, c => c.Name == "Course 2");
    }
    [Fact]
    public async Task AddAsync_Should_Add_Course_To_Database()
    {
        // Arrange
        var course = new Course
        {
            Id = Guid.NewGuid(),
            Name = "New Course",
            ShortDescription = "New description",
            LongDescriptionMarkdown = "New markdown",
            DurationDays = 4,
            TargetAudience = "Élus du CSE",
            MaxCapacity = 25,
            TrainerFirstName = "Alice",
            TrainerLastName = "Johnson"
        };

        // Act
        var result = await _repository.AddAsync(course);
        await _context.SaveChangesAsync();

        Assert.Equal(course, result);
        var savedCourse = await _context.Courses.FindAsync(course.Id);
        Assert.NotNull(savedCourse);
        Assert.Equal("New Course", savedCourse.Name);
    }
    [Fact]
    public async Task UpdateAsync_Should_Update_Course_Successfully()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var course = new Course
        {
            Id = courseId,
            Name = "Original Course",
            ShortDescription = "Original description",
            LongDescriptionMarkdown = "Original markdown",
            DurationDays = 2,
            TargetAudience = "Élus",
            MaxCapacity = 10,
            TrainerFirstName = "Bob",
            TrainerLastName = "Wilson"
        };
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        course.Name = "Updated Course Name";
        course.MaxCapacity = 30;

        // Act
        var result = await _repository.UpdateAsync(course);
        await _context.SaveChangesAsync();

        Assert.Equal(course, result);
        var updatedCourse = await _context.Courses.FindAsync(courseId);
        Assert.NotNull(updatedCourse);
        Assert.Equal("Updated Course Name", updatedCourse.Name);
        Assert.Equal(30, updatedCourse.MaxCapacity);
    }
    [Fact]
    public async Task DeleteAsync_Should_Remove_Course_From_Database()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var course = new Course
        {
            Id = courseId,
            Name = "Course to Delete",
            ShortDescription = "Description",
            LongDescriptionMarkdown = "Markdown",
            DurationDays = 1,
            TargetAudience = "Test",
            MaxCapacity = 5,
            TrainerFirstName = "Test",
            TrainerLastName = "User"
        };
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(courseId);
        await _context.SaveChangesAsync();

        // Assert
        var deletedCourse = await _context.Courses.FindAsync(courseId);
        Assert.Null(deletedCourse);
    }
    public void Dispose()
    {
        _context.Dispose();
    }
}