using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.DAL.Json;

public class JsonTestRepository : ITestRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public JsonTestRepository(string filePath)
    {
        _filePath = filePath;
    }

    private List<Test> LoadAll()
    {
        if (!File.Exists(_filePath))
            return new List<Test>();

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Test>();

        var data = JsonSerializer.Deserialize<List<Test>>(json, _options);
        return data ?? new List<Test>();
    }

    private void SaveAll(List<Test> tests)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(tests, _options);
        File.WriteAllText(_filePath, json);
    }

    public IEnumerable<Test> GetAll()
    {
        return LoadAll();
    }

    public Test? GetById(int id)
    {
        return LoadAll().FirstOrDefault(t => t.Id == id);
    }

    public void Add(Test test)
    {
        var tests = LoadAll();
        tests.Add(test);
        SaveAll(tests);
    }

    public void Update(Test test)
    {
        var tests = LoadAll();
        var index = tests.FindIndex(t => t.Id == test.Id);
        if (index >= 0)
        {
            tests[index] = test;
            SaveAll(tests);
        }
    }

    public void Delete(int id)
    {
        var tests = LoadAll();
        var existing = tests.FirstOrDefault(t => t.Id == id);
        if (existing != null)
        {
            tests.Remove(existing);
            SaveAll(tests);
        }
    }
}
