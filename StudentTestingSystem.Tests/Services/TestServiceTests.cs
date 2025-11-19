using System.Collections.Generic;
using StudentTestingSystem.BLL.Exceptions;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.Domain.Entities;
using StudentTestingSystem.Tests.Fakes;
using Xunit;

namespace StudentTestingSystem.Tests.Services;

public class TestServiceTests
{
    private (TestService service, InMemoryTestRepository testRepo) CreateService()
    {
        var questions = new[]
        {
            new Question { Id = 1, Text = "Q1" },
            new Question { Id = 2, Text = "Q2" }
        };

        var qRepo = new InMemoryQuestionRepository(questions);
        var tRepo = new InMemoryTestRepository();

        var service = new TestService(tRepo, qRepo);
        return (service, tRepo);
    }

    [Fact]
    public void CreateTest_ValidData_CreatesTest()
    {
        var (service, tRepo) = CreateService();

        var test = service.CreateTest("Тест 1", new[] { 1, 2 }, 30);

        Assert.Equal(1, test.Id);
        Assert.Equal("Тест 1", test.Name);
        Assert.Equal(2, test.QuestionIds.Count);
        Assert.Equal(30, test.TimePerQuestionSeconds);

        var all = tRepo.GetAll();
        Assert.Single(all);
    }

    [Fact]
    public void CreateTest_EmptyName_Throws()
    {
        var (service, _) = CreateService();

        Assert.Throws<ValidationException>(() =>
            service.CreateTest("  ", new[] { 1 }, 30));
    }

    [Fact]
    public void CreateTest_NoQuestions_Throws()
    {
        var (service, _) = CreateService();

        Assert.Throws<ValidationException>(() =>
            service.CreateTest("Тест без питань", new int[0], 30));
    }

    [Fact]
    public void CreateTest_QuestionDoesNotExist_Throws()
    {
        var (service, _) = CreateService();

        Assert.Throws<ValidationException>(() =>
            service.CreateTest("Тест", new[] { 999 }, 30));
    }

    [Fact]
    public void UpdateTimePerQuestion_InvalidTime_Throws()
    {
        var (service, _) = CreateService();
        var test = service.CreateTest("Тест", new[] { 1 }, 30);

        Assert.Throws<ValidationException>(() =>
            service.UpdateTimePerQuestion(test.Id, 0));
    }

    [Fact]
    public void UpdateTimePerQuestion_Valid_Updates()
    {
        var (service, _) = CreateService();
        var test = service.CreateTest("Тест", new[] { 1 }, 30);

        service.UpdateTimePerQuestion(test.Id, 45);

        var updated = service.GetTestById(test.Id);
        Assert.Equal(45, updated.TimePerQuestionSeconds);
    }
}
