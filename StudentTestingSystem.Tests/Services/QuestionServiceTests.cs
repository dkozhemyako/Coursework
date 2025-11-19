using System;
using System.Collections.Generic;
using StudentTestingSystem.BLL.Exceptions;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.Domain.Entities;
using StudentTestingSystem.Tests.Fakes;
using Xunit;

namespace StudentTestingSystem.Tests.Services;

public class QuestionServiceTests
{
    [Fact]
    public void CreateQuestion_WithValidText_CreatesQuestion()
    {
        // Arrange
        var repo = new InMemoryQuestionRepository();
        var service = new QuestionService(repo);

        // Act
        var question = service.CreateQuestion("Що таке ООП?");

        // Assert
        Assert.NotNull(question);
        Assert.Equal(1, question.Id);
        Assert.Equal("Що таке ООП?", question.Text);
    }

    [Fact]
    public void CreateQuestion_WithEmptyText_ThrowsValidationException()
    {
        var repo = new InMemoryQuestionRepository();
        var service = new QuestionService(repo);

        Assert.Throws<ValidationException>(() => service.CreateQuestion("   "));
    }

    [Fact]
    public void AddAnswer_FirstCorrectAnswer_Ok()
    {
        // Arrange
        var qRepo = new InMemoryQuestionRepository();
        var service = new QuestionService(qRepo);
        var question = service.CreateQuestion("2+2=?");

        // Act
        service.AddAnswer(question.Id, "4", true);

        // Assert
        var answers = service.GetAnswersForQuestion(question.Id);
        var correct = Assert.Single(answers);
        Assert.True(correct.IsCorrect);
        Assert.Equal("4", correct.Text);
    }

    [Fact]
    public void AddAnswer_SecondCorrectAnswer_ThrowsValidationException()
    {
        // Arrange
        var qRepo = new InMemoryQuestionRepository();
        var service = new QuestionService(qRepo);
        var question = service.CreateQuestion("2+2=?");
        service.AddAnswer(question.Id, "4", true);

        // Act + Assert
        Assert.Throws<ValidationException>(() =>
            service.AddAnswer(question.Id, "5", true));
    }

    [Fact]
    public void MarkAnswerAsCorrect_MakesOnlyOneCorrect()
    {
        // Arrange
        var qRepo = new InMemoryQuestionRepository();
        var service = new QuestionService(qRepo);
        var question = service.CreateQuestion("2+2=?");
        service.AddAnswer(question.Id, "3", false); // Id 1
        service.AddAnswer(question.Id, "4", false); // Id 2

        // Act
        service.MarkAnswerAsCorrect(question.Id, 2);

        // Assert
        var answers = service.GetAnswersForQuestion(question.Id);
        Assert.Collection(answers,
            a => Assert.False(a.IsCorrect),
            a => Assert.True(a.IsCorrect));
    }
}
