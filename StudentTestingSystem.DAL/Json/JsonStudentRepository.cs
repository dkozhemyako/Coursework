using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.DAL.Json;

public class JsonStudentRepository : IStudentRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public JsonStudentRepository(string filePath)
    {
        _filePath = filePath;
    }

    private List<Student> LoadAll()
    {
        if (!File.Exists(_filePath))
            return new List<Student>();

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Student>();

        var data = JsonSerializer.Deserialize<List<Student>>(json, _options);
        return data ?? new List<Student>();
    }

    private void SaveAll(List<Student> students)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(students, _options);
        File.WriteAllText(_filePath, json);
    }

    public IEnumerable<Student> GetAll()
    {
        return LoadAll();
    }

    public Student? GetById(int id)
    {
        return LoadAll().FirstOrDefault(s => s.Id == id);
    }

    public void Add(Student student)
    {
        var students = LoadAll();
        students.Add(student);
        SaveAll(students);
    }

    public void Update(Student student)
    {
        var students = LoadAll();
        var index = students.FindIndex(s => s.Id == student.Id);
        if (index >= 0)
        {
            students[index] = student;
            SaveAll(students);
        }
       
    }

    public void Delete(int id)
    {
        var students = LoadAll();
        var existing = students.FirstOrDefault(s => s.Id == id);
        if (existing != null)
        {
            students.Remove(existing);
            SaveAll(students);
        }
    }
}
