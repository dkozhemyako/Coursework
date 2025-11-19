using System;
using System.Collections.Generic;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.Domain.Entities;
using StudentTestingSystem.Tests.Fakes;
using Xunit;

namespace StudentTestingSystem.Tests.Services;

public class TestingServiceTests
{
    private (TestingService service, Test test, Student student) CreateScenario()
    {
        var question = new Question
        {
            Id = 1,
            Text = "2+2=?",
            Answers = new List<Answer>
            {
                new() { Id = 1, Text = "3", IsCorrect = false },
                new() { Id = 2, Text = "4", IsCorrect = true }
            }
        };

        var qRepo = new InMemoryQuestionRepository(new[] { question });
        var resultRepo = new InMemoryTestResultRepository();

        var service = new TestingService(qRepo, resultRepo);

        var test = new Test
        {
            Id = 10,
            Name = "Математика",
            QuestionIds = new List<int> { 1 },
            TimePerQuestionSeconds = 30
        };

        var student = new Student { Id = 5, Name = "Іван" };

        return (service, test, student);
    }

    [Fact]
    public void EvaluateTest_AllCorrect_Returns100Percent()
    {
        var (service, test, student) = CreateScenario();

        var answers = new Dictionary<int, int>
        {
            { 1, 2 } // питання 1 -> відповідь 2 (правильна)
        };

        var start = DateTime.Now;
        var finish = start.AddSeconds(20);

        var result = service.EvaluateTest(student, test, answers, start, finish);

        Assert.Equal(1, result.CorrectAnswers);
        Assert.Equal(1, result.TotalQuestions);
        Assert.Equal(100.0, result.Percent);
    }

    [Fact]
    public void EvaluateTest_SkippedQuestion_CountsAsWrong()
    {
        var (service, test, student) = CreateScenario();

        var answers = new Dictionary<int, int>(); // нічого не відповіли

        var start = DateTime.Now;
        var finish = start.AddSeconds(5);

        var result = service.EvaluateTest(student, test, answers, start, finish);

        Assert.Equal(0, result.CorrectAnswers);
        Assert.Equal(1, result.TotalQuestions);
        Assert.Equal(0.0, result.Percent);
    }
}
