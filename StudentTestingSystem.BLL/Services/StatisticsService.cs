using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.BLL.Services;

public class StatisticsService
{
    private readonly ITestResultRepository _testResultRepository;

    public StatisticsService(ITestResultRepository testResultRepository)
    {
        _testResultRepository = testResultRepository;
    }

    public IEnumerable<TestResult> GetResultsByStudent(int studentId)
    {
        return _testResultRepository
            .GetAll()
            .Where(r => r.StudentId == studentId)
            .OrderByDescending(r => r.StartedAt);
    }

    public IEnumerable<TestResult> GetResultsByTest(int testId)
    {
        return _testResultRepository
            .GetAll()
            .Where(r => r.TestId == testId)
            .OrderByDescending(r => r.StartedAt);
    }


    public double GetAveragePercentForTest(int testId)
    {
        var results = _testResultRepository
            .GetAll()
            .Where(r => r.TestId == testId)
            .ToList();

        if (!results.Any())
            return 0.0;

        return results.Average(r => r.Percent);
    }
}
