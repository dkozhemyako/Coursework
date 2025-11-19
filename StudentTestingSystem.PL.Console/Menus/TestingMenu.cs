using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.Domain.Entities;
using StudentTestingSystem.PL.ConsoleApp;

namespace StudentTestingSystem.PL.ConsoleApp;

public class TestingMenu
{
    private readonly StudentService _studentService;
    private readonly TestService _testService;
    private readonly TestingService _testingService;

    public TestingMenu(
        StudentService studentService,
        TestService testService,
        TestingService testingService)
    {
        _studentService = studentService;
        _testService = testService;
        _testingService = testingService;
    }

    public void Show()
    {
        Console.Clear();
        Console.WriteLine("=== Run test ===");
        Console.Write("Enter student name: ");
        var name = Console.ReadLine() ?? string.Empty;

        var student = _studentService.GetOrCreateStudent(name);

        var tests = _testService.GetAllTests().ToList();
        if (!tests.Any())
        {
            Console.WriteLine("No tests available.");
            ConsoleHelpers.PressEnter();
            return;
        }

        Console.WriteLine("Available tests:");
        foreach (var t in tests)
            Console.WriteLine($"{t.Id}: {t.Name}");

        int testId = ConsoleHelpers.ReadInt("Test Id: ");
        var test = _testService.GetTestById(testId);

        var questions = _testingService.GetQuestionsForTest(test);
        var answersByQuestion = new Dictionary<int, int>();

        Console.WriteLine("Test will start now. To exit early enter '0'.");
        ConsoleHelpers.PressEnter("Press Enter to start...");

        var startedAt = DateTime.Now;

        foreach (var q in questions)
        {
            Console.Clear();
            Console.WriteLine($"Question {q.Id}: {q.Text}");
            var answers = _testingService.GetShuffledAnswersForQuestion(q).ToList();

            for (int i = 0; i < answers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {answers[i].Text}");
            }

            Console.Write("Your choice (number, or 0 to exit): ");
            var input = Console.ReadLine();

            if (input == "0")
            {
                Console.WriteLine("Early exit from the test.");
                break;
            }

            if (!int.TryParse(input, out int index) || index < 1 || index > answers.Count)
            {
                Console.WriteLine("Invalid choice, answer not counted.");
                ConsoleHelpers.PressEnter();
                continue;
            }

            var chosenAnswer = answers[index - 1];
            answersByQuestion[q.Id] = chosenAnswer.Id;
        }

        var finishedAt = DateTime.Now;

        var result = _testingService.EvaluateTest(student, test, answersByQuestion, startedAt, finishedAt);

        Console.Clear();
        Console.WriteLine("=== Test result ===");
        Console.WriteLine($"Student: {student.Name}");
        Console.WriteLine($"Test: {test.Name}");
        Console.WriteLine($"Correct answers: {result.CorrectAnswers}/{result.TotalQuestions}");
        Console.WriteLine($"Percent: {result.Percent}%");
        Console.WriteLine($"Duration (seconds): {result.DurationSeconds}");
        ConsoleHelpers.PressEnter();
    }
}
