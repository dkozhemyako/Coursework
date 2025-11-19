using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.Tests.Fakes;

public class InMemoryTestRepository : ITestRepository
{
    private readonly List<Test> _tests;

    public InMemoryTestRepository(IEnumerable<Test>? initial = null)
    {
        _tests = initial?.ToList() ?? new List<Test>();
    }

    public IEnumerable<Test> GetAll() => _tests;

    public Test? GetById(int id) => _tests.FirstOrDefault(t => t.Id == id);

    public void Add(Test test) => _tests.Add(test);

    public void Update(Test test)
    {
        var index = _tests.FindIndex(t => t.Id == test.Id);
        if (index >= 0)
            _tests[index] = test;
    }

    public void Delete(int id)
    {
        var existing = _tests.FirstOrDefault(t => t.Id == id);
        if (existing != null)
            _tests.Remove(existing);
    }
}
