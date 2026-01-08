using FluentAssertions;
using GreenTrack.Backend.Models;

namespace GreenTrack.Backend.Tests.Models;

public class PipelineTests
{
    [Fact]
    public void Pipeline_CanBeCreated_WithValidProperties()
    {
        // Arrange & Act
        var pipeline = new Pipeline
        {
            Id = 1,
            Name = ".gitlab-ci",
            RunDate = DateTime.UtcNow,
            DurationMinutes = 5.0,
            CpuUsage = 100.0,
            MemoryUsage = 50.0,
            CarbonKg = 0.001,
            ProjectId = 1
        };

        // Assert
        pipeline.Id.Should().Be(1);
        pipeline.Name.Should().Be(".gitlab-ci");
        pipeline.DurationMinutes.Should().Be(5.0);
        pipeline.CpuUsage.Should().Be(100.0);
        pipeline.MemoryUsage.Should().Be(50.0);
        pipeline.CarbonKg.Should().Be(0.001);
        pipeline.ProjectId.Should().Be(1);
    }

    [Fact]
    public void Pipeline_CarbonKg_ShouldBePositive()
    {
        // Arrange & Act
        var pipeline = new Pipeline
        {
            Name = ".gitlab-ci",
            RunDate = DateTime.UtcNow,
            DurationMinutes = 5.0,
            CpuUsage = 100.0,
            MemoryUsage = 50.0,
            CarbonKg = 0.001
        };

        // Assert
        pipeline.CarbonKg.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Pipeline_BelongsToProject()
    {
        // Arrange
        var project = new Project
        {
            Id = 1,
            Name = "test-project",
            Url = "https://gitlab.com/test/project.git",
            CreatedAt = DateTime.UtcNow
        };

        var pipeline = new Pipeline
        {
            Name = ".gitlab-ci",
            RunDate = DateTime.UtcNow,
            DurationMinutes = 5.0,
            CpuUsage = 100.0,
            MemoryUsage = 50.0,
            CarbonKg = 0.001,
            ProjectId = project.Id,
            Project = project
        };

        // Assert
        pipeline.Project.Should().NotBeNull();
        pipeline.Project.Should().Be(project);
        pipeline.ProjectId.Should().Be(project.Id);
    }
}
