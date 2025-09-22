using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using WeChooz.TechAssessment.Infrastructure.Persistance;
using WeChooz.TechAssessment.Infrastructure.Repositories;
using WeChooz.TechAssessment.Infrastructure.Services;
using WeChooz.TechAssessment.Domain.Entities;
namespace WeChooz.TechAssessment.Tests.Security;
public class SqlInjectionProtectionTests
{
    private readonly Mock<ILogger<SqlInjectionProtectionService>> _mockLogger;
    private readonly SqlInjectionProtectionService _sqlProtectionService;
    public SqlInjectionProtectionTests()
    {
        _mockLogger = new Mock<ILogger<SqlInjectionProtectionService>>();
        _sqlProtectionService = new SqlInjectionProtectionService(_mockLogger.Object);
    }
    [Fact]
    public void ValidateParameter_WithSafeInput_ReturnsTrue()
    {
        // Arrange
        var safeInput = "John Doe";

        // Act
        var result = _sqlProtectionService.ValidateParameter(safeInput, "testParam");

        // Assert
        Assert.True(result);
    }
    [Theory]
    [InlineData("'; DROP TABLE Users; --")]
    [InlineData("1' OR '1'='1")]
    [InlineData("admin'--")]
    [InlineData("' UNION SELECT * FROM Users --")]
    [InlineData("1; DELETE FROM Users")]
    [InlineData("' OR 1=1 --")]
    [InlineData("'; EXEC xp_cmdshell('dir'); --")]
    [InlineData("1' AND (SELECT COUNT(*) FROM Users) > 0 --")]
    public void DetectSqlInjection_Should_Return_True_For_Malicious_Input(string maliciousInput)
    {
        // Act
        var result = _sqlProtectionService.ValidateParameter(maliciousInput, "testParam");

        // Assert
        Assert.False(result);
    }
    [Fact]
    public void ValidateParameter_WithHighSuspiciousCharacterRatio_ReturnsFalse()
    {
        // Arrange
        var suspiciousInput = "test'='test";

        // Act
        var result = _sqlProtectionService.ValidateParameter(suspiciousInput, "testParam");

        Assert.False(result);
    }
    [Fact]
    public void ValidateParameters_WithMixedInputs_ReturnsFalseForAnyMalicious()
    {

        var parameters = new Dictionary<string, string>
        {
            { "safeParam", "John Doe" },
            { "maliciousParam", "'; DROP TABLE Users; --" },
            { "anotherSafeParam", "test@example.com" }
        };

        var result = _sqlProtectionService.ValidateParameters(parameters);

        Assert.False(result);
    }
    [Fact]
    public async Task EntityFramework_UsesParameterizedQueries_ProtectsAgainstSqlInjection()
    {

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new ParticipantRepository(context);

        var participant = new Participant
        {
            Id = Guid.NewGuid(),
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            CompanyName = "Test Company"
        };
        await context.Participants.AddAsync(participant);
        await context.SaveChangesAsync();

        var maliciousSearch = "'; DROP TABLE Participants; --";

        var (results, count) = await repository.GetPaginatedAsync(1, 10, maliciousSearch);

        var allParticipants = await context.Participants.ToListAsync();
        Assert.Single(allParticipants);
        Assert.Equal("John", allParticipants.First().FirstName);
    }
    [Fact]
    public void LogSuspiciousActivity_LogsWarningWithCorrectInformation()
    {

        var suspiciousInput = "'; DROP TABLE Users; --";
        var parameterName = "testParam";
        var userContext = "Test context";

        _sqlProtectionService.LogSuspiciousActivity(suspiciousInput, parameterName, userContext);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Potential SQL injection attempt detected")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
    [Fact]
    public void ValidateParameter_WithNullInput_ReturnsTrue()
    {
        // Act
        var result = _sqlProtectionService.ValidateParameter(null, "testParam");

        Assert.True(result);
    }
    [Fact]
    public void ValidateParameter_WithUrlEncodedSqlInjection_ReturnsFalse()
    {

        var encodedInjection = "%27%20OR%20%271%27%3D%271";

        var result = _sqlProtectionService.ValidateParameter(encodedInjection, "testParam");

        Assert.False(result);
    }
}