using System;
using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.BLL.Exceptions;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.BLL.Services;

public class StudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public IEnumerable<Student> GetAllStudents()
    {
        return _studentRepository.GetAll();
    }

    public Student GetStudentById(int id)
    {
        var student = _studentRepository.GetById(id);
        if (student == null)
            throw new ValidationException($"Студента з Id={id} не знайдено.");

        return student;
    }

    public Student GetOrCreateStudent(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Ім'я студента не може бути порожнім.");

        name = name.Trim();

        var existing = _studentRepository
            .GetAll()
            .FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
            return existing;

        var students = _studentRepository.GetAll().ToList();
        int newId = students.Any() ? students.Max(s => s.Id) + 1 : 1;

        var student = new Student
        {
            Id = newId,
            Name = name
        };

        _studentRepository.Add(student);
        return student;
    }
}
