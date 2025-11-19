using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.DAL.Interfaces;

public interface ITestResultRepository
{
    IEnumerable<TestResult> GetAll();
    TestResult? GetById(int id);
    void Add(TestResult result);
    void Update(TestResult result);
    void Delete(int id);
}
