using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.Tests.Fakes;

public class InMemoryQuestionRepository : IQuestionRepository
{
    private readonly List<Question> _questions;

    public InMemoryQuestionRepository(IEnumerable<Question>? initial = null)
    {
        _questions = initial?.ToList() ?? new List<Question>();
    }

    public IEnumerable<Question> GetAll() => _questions;

    public Question? GetById(int id) => _questions.FirstOrDefault(q => q.Id == id);

    public void Add(Question question) => _questions.Add(question);

    public void Update(Question question)
    {
        var index = _questions.FindIndex(q => q.Id == question.Id);
        if (index >= 0)
            _questions[index] = question;
    }

    public void Delete(int id)
    {
        var existing = _questions.FirstOrDefault(q => q.Id == id);
        if (existing != null)
            _questions.Remove(existing);
    }
}
