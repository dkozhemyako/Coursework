using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.DAL.Interfaces;

public interface ITestRepository
{
    IEnumerable<Test> GetAll();
    Test? GetById(int id);
    void Add(Test test);
    void Update(Test test);
    void Delete(int id);
}
