using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.DAL.Json;

public class JsonTestResultRepository : ITestResultRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public JsonTestResultRepository(string filePath)
    {
        _filePath = filePath;
    }

    private List<TestResult> LoadAll()
    {
        if (!File.Exists(_filePath))
            return new List<TestResult>();

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<TestResult>();

        var data = JsonSerializer.Deserialize<List<TestResult>>(json, _options);
        return data ?? new List<TestResult>();
    }

    private void SaveAll(List<TestResult> results)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(results, _options);
        File.WriteAllText(_filePath, json);
    }

    public IEnumerable<TestResult> GetAll()
    {
        return LoadAll();
    }

    public TestResult? GetById(int id)
    {
        return LoadAll().FirstOrDefault(r => r.Id == id);
    }

    public void Add(TestResult result)
    {
        var results = LoadAll();
        results.Add(result);
        SaveAll(results);
    }

    public void Update(TestResult result)
    {
        var results = LoadAll();
        var index = results.FindIndex(r => r.Id == result.Id);
        if (index >= 0)
        {
            results[index] = result;
            SaveAll(results);
        }
    }

    public void Delete(int id)
    {
        var results = LoadAll();
        var existing = results.FirstOrDefault(r => r.Id == id);
        if (existing != null)
        {
            results.Remove(existing);
            SaveAll(results);
        }
    }
}
