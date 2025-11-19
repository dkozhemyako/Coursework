using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.Tests.Fakes;

public class InMemoryTestResultRepository : ITestResultRepository
{
    private readonly List<TestResult> _results;

    public InMemoryTestResultRepository(IEnumerable<TestResult>? initial = null)
    {
        _results = initial?.ToList() ?? new List<TestResult>();
    }

    public IEnumerable<TestResult> GetAll() => _results;

    public TestResult? GetById(int id) => _results.FirstOrDefault(r => r.Id == id);

    public void Add(TestResult result) => _results.Add(result);

    public void Update(TestResult result)
    {
        var index = _results.FindIndex(r => r.Id == result.Id);
        if (index >= 0)
            _results[index] = result;
    }

    public void Delete(int id)
    {
        var existing = _results.FirstOrDefault(r => r.Id == id);
        if (existing != null)
            _results.Remove(existing);
    }
}
