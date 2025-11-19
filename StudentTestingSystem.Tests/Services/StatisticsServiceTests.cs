using System;
using System.Collections.Generic;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.Domain.Entities;
using StudentTestingSystem.Tests.Fakes;
using Xunit;

namespace StudentTestingSystem.Tests.Services;

public class StatisticsServiceTests
{
    [Fact]
    public void GetResultsByStudent_ReturnsOnlyThatStudent()
    {
        // Arrange
        var results = new List<TestResult>
        {
            new() { Id = 1, StudentId = 1, TestId = 10, Percent = 80, StartedAt = DateTime.Now },
            new() { Id = 2, StudentId = 2, TestId = 10, Percent = 90, StartedAt = DateTime.Now },
            new() { Id = 3, StudentId = 1, TestId = 11, Percent = 70, StartedAt = DateTime.Now }
        };

        var repo = new InMemoryTestResultRepository(results);
        var service = new StatisticsService(repo);

        // Act
        var student1Results = service.GetResultsByStudent(1);

        // Assert
        var list = new List<TestResult>(student1Results);
        Assert.Equal(2, list.Count);
        Assert.All(list, r => Assert.Equal(1, r.StudentId));
    }

    [Fact]
    public void GetAveragePercentForTest_ComputesCorrectly()
    {
        var results = new List<TestResult>
        {
            new() { Id = 1, StudentId = 1, TestId = 10, Percent = 80 },
            new() { Id = 2, StudentId = 2, TestId = 10, Percent = 100 },
            new() { Id = 3, StudentId = 3, TestId = 11, Percent = 60 }
        };

        var repo = new InMemoryTestResultRepository(results);
        var service = new StatisticsService(repo);

        var avg = service.GetAveragePercentForTest(10);

        Assert.Equal(90, avg);
    }
}
