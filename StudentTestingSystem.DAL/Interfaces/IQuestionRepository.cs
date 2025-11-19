using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.DAL.Interfaces;

public interface IQuestionRepository
{
    IEnumerable<Question> GetAll();
    Question? GetById(int id);
    void Add(Question question);
    void Update(Question question);
    void Delete(int id);
}
