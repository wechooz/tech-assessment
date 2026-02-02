using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WeChooz.TechAssessment.Data;
using WeChooz.TechAssessment.Web.Admin.Dtos;
using Home = WeChooz.TechAssessment.Web.Home;
using Admin = WeChooz.TechAssessment.Web.Admin;
using WeChooz.TechAssessment.Data.Entities;

namespace WeChooz.TechAssessment.Tests;

public class ControllerTests
{
    [Fact]
    public async Task GetHomeSessionReturnValues()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);
        var controller = new Home.SessionsController(context);

        // Act
        var result = await controller.GetSessions(null, null, null, null, null, null);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task AddSession_returns_CreatedAtAction()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var ctx = new AppDbContext(options);

        var controller = new Admin.SessionsController(ctx);

        // Simuler un utilisateur avec rôle formation
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Role, "formation") },
            "TestAuth"));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        var dto = new SessionCreateDto { CoursId = 1, Date = DateTime.UtcNow, Delivrance = "A distance" };

        // Act
        var result = await controller.AddSession(dto);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result);
        var session = Assert.IsType<Session>(created.Value);

        Assert.Equal(1, session.CoursId);
        Assert.True(session.Id >= 0);
    }
}
