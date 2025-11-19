using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.DAL.Json;

public class JsonQuestionRepository : IQuestionRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public JsonQuestionRepository(string filePath)
    {
        _filePath = filePath;
    }

    private List<Question> LoadAll()
    {
        if (!File.Exists(_filePath))
            return new List<Question>();

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Question>();

        var data = JsonSerializer.Deserialize<List<Question>>(json, _options);
        return data ?? new List<Question>();
    }

    private void SaveAll(List<Question> questions)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(questions, _options);
        File.WriteAllText(_filePath, json);
    }

    public IEnumerable<Question> GetAll()
    {
        return LoadAll();
    }

    public Question? GetById(int id)
    {
        return LoadAll().FirstOrDefault(q => q.Id == id);
    }

    public void Add(Question question)
    {
        var questions = LoadAll();
        questions.Add(question);
        SaveAll(questions);
    }

    public void Update(Question question)
    {
        var questions = LoadAll();
        var index = questions.FindIndex(q => q.Id == question.Id);
        if (index >= 0)
        {
            questions[index] = question;
            SaveAll(questions);
        }
    }

    public void Delete(int id)
    {
        var questions = LoadAll();
        var existing = questions.FirstOrDefault(q => q.Id == id);
        if (existing != null)
        {
            questions.Remove(existing);
            SaveAll(questions);
        }
    }
}
