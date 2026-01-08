using FluentAssertions;
using GreenTrack.Backend.Controllers;
using GreenTrack.Backend.Data;
using GreenTrack.Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenTrack.Backend.Tests.Controllers;

public class ProjectsControllerTests : IDisposable
{
    private readonly GreenTrackContext _context;
    private readonly ProjectsController _controller;

    public ProjectsControllerTests()
    {
        var options = new DbContextOptionsBuilder<GreenTrackContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new GreenTrackContext(options);
        _controller = new ProjectsController(_context);
    }

    [Fact]
    public async Task GetProjects_ReturnsEmptyList_WhenNoProjects()
    {
        // Act
        var result = await _controller.GetProjects();

        // Assert
        result.Value.Should().NotBeNull();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetProjects_ReturnsAllProjects_WithPipelines()
    {
        // Arrange
        var project = new Project
        {
            Name = "test-project",
            Url = "https://gitlab.com/test/project.git",
            CreatedAt = DateTime.UtcNow,
            Pipelines = new List<Pipeline>
            {
                new Pipeline
                {
                    Name = ".gitlab-ci",
                    RunDate = DateTime.UtcNow,
                    DurationMinutes = 5.0,
                    CpuUsage = 100.0,
                    MemoryUsage = 50.0,
                    CarbonKg = 0.001
                }
            }
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetProjects();

        // Assert
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(1);
        result.Value!.First().Name.Should().Be("test-project");
        result.Value.First().Pipelines.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateProject_AddsNewProject_ReturnsCreatedResult()
    {
        // Arrange
        var newProject = new Project
        {
            Name = "new-project",
            Url = "https://gitlab.com/new/project.git",
            CreatedAt = DateTime.UtcNow,
            Pipelines = new List<Pipeline>()
        };

        // Act
        var result = await _controller.CreateProject(newProject);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult!.Value.Should().BeEquivalentTo(newProject, options => options.Excluding(p => p.Id));

        var projectsInDb = await _context.Projects.ToListAsync();
        projectsInDb.Should().HaveCount(1);
        projectsInDb.First().Name.Should().Be("new-project");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
