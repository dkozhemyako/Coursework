using System;
using System.IO;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.DAL.Json;
using static System.Net.Mime.MediaTypeNames;

namespace StudentTestingSystem.PL.ConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        string dataDir = Path.Combine(Environment.CurrentDirectory, "Data");

        var studentRepo = new JsonStudentRepository(Path.Combine(dataDir, "students.json"));
        var questionRepo = new JsonQuestionRepository(Path.Combine(dataDir, "questions.json"));
        var testRepo = new JsonTestRepository(Path.Combine(dataDir, "tests.json"));
        var testResultRepo = new JsonTestResultRepository(Path.Combine(dataDir, "results.json"));

        var studentService = new StudentService(studentRepo);
        var questionService = new QuestionService(questionRepo);
        var testService = new TestService(testRepo, questionRepo);
        var testingService = new TestingService(questionRepo, testResultRepo);
        var statisticsService = new StatisticsService(testResultRepo);

        var app = new Application(
            studentService,
            questionService,
            testService,
            testingService,
            statisticsService);

        app.Run();
    }
}
