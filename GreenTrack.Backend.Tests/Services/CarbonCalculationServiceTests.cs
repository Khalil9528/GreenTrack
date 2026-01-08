using FluentAssertions;
using GreenTrack.Backend.Services;

namespace GreenTrack.Backend.Tests.Services;

public class CarbonCalculationServiceTests
{
    private readonly CarbonCalculationService _service;

    public CarbonCalculationServiceTests()
    {
        _service = new CarbonCalculationService();
    }

    [Fact]
    public void CalculateCarbonEmissions_WithValidInputs_ReturnsPositiveValue()
    {
        // Arrange
        double durationMinutes = 10.0;
        double cpuWatts = 100.0;
        double memoryWatts = 50.0;

        // Act
        double result = _service.CalculateCarbonEmissions(durationMinutes, cpuWatts, memoryWatts);

        // Assert
        result.Should().BeGreaterThan(0);
    }

    [Fact]
    public void CalculateCarbonEmissions_WithZeroDuration_ReturnsSmallValue()
    {
        // Arrange
        double durationMinutes = 0.0;
        double cpuWatts = 100.0;
        double memoryWatts = 50.0;

        // Act
        double result = _service.CalculateCarbonEmissions(durationMinutes, cpuWatts, memoryWatts);

        // Assert
        result.Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public void CalculateCarbonEmissions_WithZeroPower_ReturnsZero()
    {
        // Arrange
        double durationMinutes = 10.0;
        double cpuWatts = 0.0;
        double memoryWatts = 0.0;

        // Act
        double result = _service.CalculateCarbonEmissions(durationMinutes, cpuWatts, memoryWatts);

        // Assert
        result.Should().Be(0);
    }

    [Theory]
    [InlineData(1.0, 100.0, 50.0)]
    [InlineData(5.0, 200.0, 100.0)]
    [InlineData(10.0, 150.0, 75.0)]
    public void CalculateCarbonEmissions_WithVariousInputs_ReturnsConsistentResults(
        double duration, double cpu, double memory)
    {
        // Act
        double result = _service.CalculateCarbonEmissions(duration, cpu, memory);

        // Assert
        result.Should().BeGreaterThan(0);
        result.Should().BeLessThan(10.0); // Reasonable upper bound
    }
}
