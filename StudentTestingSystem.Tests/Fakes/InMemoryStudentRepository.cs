using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.Tests.Fakes;

public class InMemoryStudentRepository : IStudentRepository
{
    private readonly List<Student> _students;

    public InMemoryStudentRepository(IEnumerable<Student>? initial = null)
    {
        _students = initial?.ToList() ?? new List<Student>();
    }

    public IEnumerable<Student> GetAll() => _students;

    public Student? GetById(int id) => _students.FirstOrDefault(s => s.Id == id);

    public void Add(Student student) => _students.Add(student);

    public void Update(Student student)
    {
        var index = _students.FindIndex(s => s.Id == student.Id);
        if (index >= 0)
            _students[index] = student;
    }

    public void Delete(int id)
    {
        var existing = _students.FirstOrDefault(s => s.Id == id);
        if (existing != null)
            _students.Remove(existing);
    }
}
