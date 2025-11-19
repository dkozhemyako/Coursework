using System;
using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.BLL.Exceptions;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.BLL.Services;

public class TestingService
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ITestResultRepository _testResultRepository;
    private readonly Random _random = new();

    public TestingService(
        IQuestionRepository questionRepository,
        ITestResultRepository testResultRepository)
    {
        _questionRepository = questionRepository;
        _testResultRepository = testResultRepository;
    }

    public IList<Question> GetQuestionsForTest(Test test)
    {
        var allQuestions = _questionRepository.GetAll().ToList();
        var questions = new List<Question>();

        foreach (var id in test.QuestionIds)
        {
            var q = allQuestions.FirstOrDefault(x => x.Id == id);
            if (q == null)
                throw new ValidationException($"Питання з Id={id}, що входить до тесту, не знайдено.");

            questions.Add(q);
        }

        return questions;
    }

    public IList<Answer> GetShuffledAnswersForQuestion(Question question)
    {
        if (!question.Answers.Any(a => a.IsCorrect))
            throw new ValidationException("Для питання немає правильної відповіді.");

        if (!question.Answers.Any())
            throw new ValidationException("У питання немає жодної відповіді.");

        return question.Answers
            .OrderBy(_ => _random.Next())
            .ToList();
    }


    public TestResult EvaluateTest(
        Student student,
        Test test,
        IDictionary<int, int> answersByQuestionId,
        DateTime startedAt,
        DateTime finishedAt)
    {
        if (student == null)
            throw new ValidationException("Студент не вказаний.");

        if (test == null)
            throw new ValidationException("Тест не вказаний.");

        if (finishedAt < startedAt)
            finishedAt = startedAt;

        var questions = GetQuestionsForTest(test);

        int totalQuestions = questions.Count;
        int correctAnswers = 0;

        foreach (var question in questions)
        {
            int chosenAnswerId;
            bool hasAnswer = answersByQuestionId.TryGetValue(question.Id, out chosenAnswerId);

            if (!hasAnswer)
            {
                continue;
            }

            var answer = question.Answers.FirstOrDefault(a => a.Id == chosenAnswerId);
            if (answer != null && answer.IsCorrect)
            {
                correctAnswers++;
            }
        }

        double percent = totalQuestions > 0
            ? (double)correctAnswers / totalQuestions * 100.0
            : 0.0;

        int durationSeconds = (int)(finishedAt - startedAt).TotalSeconds;

        var allResults = _testResultRepository.GetAll().ToList();
        int newId = allResults.Any() ? allResults.Max(r => r.Id) + 1 : 1;

        var result = new TestResult
        {
            Id = newId,
            StudentId = student.Id,
            TestId = test.Id,
            StartedAt = startedAt,
            FinishedAt = finishedAt,
            CorrectAnswers = correctAnswers,
            TotalQuestions = totalQuestions,
            Percent = Math.Round(percent, 2),
            DurationSeconds = durationSeconds
        };

        _testResultRepository.Add(result);
        return result;
    }
}
