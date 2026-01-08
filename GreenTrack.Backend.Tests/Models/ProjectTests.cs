using FluentAssertions;
using GreenTrack.Backend.Models;

namespace GreenTrack.Backend.Tests.Models;

public class ProjectTests
{
    [Fact]
    public void Project_CanBeCreated_WithValidProperties()
    {
        // Arrange & Act
        var project = new Project
        {
            Id = 1,
            Name = "test-project",
            Url = "https://gitlab.com/test/project.git",
            CreatedAt = DateTime.UtcNow,
            Pipelines = new List<Pipeline>()
        };

        // Assert
        project.Id.Should().Be(1);
        project.Name.Should().Be("test-project");
        project.Url.Should().Be("https://gitlab.com/test/project.git");
        project.Pipelines.Should().NotBeNull();
        project.Pipelines.Should().BeEmpty();
    }

    [Fact]
    public void Project_CanHaveMultiplePipelines()
    {
        // Arrange
        var project = new Project
        {
            Name = "test-project",
            Url = "https://gitlab.com/test/project.git",
            CreatedAt = DateTime.UtcNow,
            Pipelines = new List<Pipeline>()
        };

        var pipeline1 = new Pipeline
        {
            Name = ".gitlab-ci",
            RunDate = DateTime.UtcNow,
            DurationMinutes = 5.0,
            CpuUsage = 100.0,
            MemoryUsage = 50.0,
            CarbonKg = 0.001,
            Project = project
        };

        var pipeline2 = new Pipeline
        {
            Name = ".gitlab-ci",
            RunDate = DateTime.UtcNow.AddHours(1),
            DurationMinutes = 6.0,
            CpuUsage = 110.0,
            MemoryUsage = 55.0,
            CarbonKg = 0.0012,
            Project = project
        };

        // Act
        project.Pipelines.Add(pipeline1);
        project.Pipelines.Add(pipeline2);

        // Assert
        project.Pipelines.Should().HaveCount(2);
        project.Pipelines.Should().Contain(pipeline1);
        project.Pipelines.Should().Contain(pipeline2);
    }
}
