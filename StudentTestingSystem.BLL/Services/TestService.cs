using System;
using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.BLL.Exceptions;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.BLL.Services;

public class TestService
{
    private readonly ITestRepository _testRepository;
    private readonly IQuestionRepository _questionRepository;

    public TestService(ITestRepository testRepository, IQuestionRepository questionRepository)
    {
        _testRepository = testRepository;
        _questionRepository = questionRepository;
    }

    public IEnumerable<Test> GetAllTests()
    {
        return _testRepository.GetAll();
    }

    public Test GetTestById(int id)
    {
        var test = _testRepository.GetById(id);
        if (test == null)
            throw new ValidationException($"Тест з Id={id} не знайдено.");

        return test;
    }

    public Test CreateTest(string name, IEnumerable<int> questionIds, int timePerQuestionSeconds)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Назва тесту не може бути порожньою.");

        var questionIdList = questionIds?.Distinct().ToList() ?? new List<int>();
        if (!questionIdList.Any())
            throw new ValidationException("Тест повинен містити хоча б одне питання.");

        if (timePerQuestionSeconds <= 0)
            throw new ValidationException("Час на одне питання повинен бути більшим за 0.");

        var allQuestions = _questionRepository.GetAll().ToList();
        var missingIds = questionIdList
            .Where(id => allQuestions.All(q => q.Id != id))
            .ToList();

        if (missingIds.Any())
        {
            throw new ValidationException(
                "Не всі питання існують. Відсутні Id: " + string.Join(", ", missingIds));
        }

        var tests = _testRepository.GetAll().ToList();
        int newId = tests.Any() ? tests.Max(t => t.Id) + 1 : 1;

        var test = new Test
        {
            Id = newId,
            Name = name.Trim(),
            QuestionIds = questionIdList,
            TimePerQuestionSeconds = timePerQuestionSeconds
        };

        _testRepository.Add(test);
        return test;
    }

    public void UpdateTestName(int testId, string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ValidationException("Назва тесту не може бути порожньою.");

        var test = GetTestById(testId);
        test.Name = newName.Trim();

        _testRepository.Update(test);
    }

    public void UpdateTestQuestions(int testId, IEnumerable<int> questionIds)
    {
        var test = GetTestById(testId);

        var questionIdList = questionIds?.Distinct().ToList() ?? new List<int>();
        if (!questionIdList.Any())
            throw new ValidationException("Тест повинен містити хоча б одне питання.");

        var allQuestions = _questionRepository.GetAll().ToList();
        var missingIds = questionIdList
            .Where(id => allQuestions.All(q => q.Id != id))
            .ToList();

        if (missingIds.Any())
        {
            throw new ValidationException(
                "Не всі питання існують. Відсутні Id: " + string.Join(", ", missingIds));
        }

        test.QuestionIds = questionIdList;
        _testRepository.Update(test);
    }

    public void UpdateTimePerQuestion(int testId, int timePerQuestionSeconds)
    {
        if (timePerQuestionSeconds <= 0)
            throw new ValidationException("Час на одне питання повинен бути більшим за 0.");

        var test = GetTestById(testId);
        test.TimePerQuestionSeconds = timePerQuestionSeconds;

        _testRepository.Update(test);
    }

    public IEnumerable<Test> SearchTests(string searchTerm)
    {
        searchTerm = searchTerm?.Trim() ?? string.Empty;

        var tests = _testRepository.GetAll();

        if (string.IsNullOrEmpty(searchTerm))
            return tests;

        return tests
            .Where(t => t.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
    }

    public void DeleteTest(int testId)
    {
        _testRepository.Delete(testId);
    }
}
