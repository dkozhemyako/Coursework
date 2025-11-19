using System;
using System.Linq;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.PL.ConsoleApp;

namespace StudentTestingSystem.PL.ConsoleApp;

public class StatisticsMenu
{
    private readonly StudentService _studentService;
    private readonly TestService _testService;
    private readonly StatisticsService _statisticsService;

    public StatisticsMenu(
        StudentService studentService,
        TestService testService,
        StatisticsService statisticsService)
    {
        _studentService = studentService;
        _testService = testService;
        _statisticsService = statisticsService;
    }

    public void Show()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();
            Console.WriteLine("=== Statistics ===");
            Console.WriteLine("1. Student history");
            Console.WriteLine("2. Test results");
            Console.WriteLine("0. Back");
            Console.Write("Your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowStudentHistory();
                    break;
                case "2":
                    ShowTestResults();
                    break;
                case "0":
                    back = true;
                    break;
                default:
                    ConsoleHelpers.PressEnter("Invalid choice. Press Enter...");
                    break;
            }
        }
    }

    private void ShowStudentHistory()
    {
        Console.Clear();
        Console.Write("Enter student name: ");
        var name = Console.ReadLine() ?? string.Empty;

        var student = _studentService.GetOrCreateStudent(name);

        var results = _statisticsService.GetResultsByStudent(student.Id).ToList();
        if (!results.Any())
        {
            Console.WriteLine("This student has no results yet.");
        }
        else
        {
            Console.WriteLine($"History for: {student.Name}");
            foreach (var r in results)
            {
                var test = _testService.GetTestById(r.TestId);
                Console.WriteLine($"{r.StartedAt:g} | {test.Name} | {r.Percent}% ({r.CorrectAnswers}/{r.TotalQuestions})");
            }
        }

        ConsoleHelpers.PressEnter();
    }

    private void ShowTestResults()
    {
        Console.Clear();
        var tests = _testService.GetAllTests().ToList();
        if (!tests.Any())
        {
            Console.WriteLine("No tests yet.");
            ConsoleHelpers.PressEnter();
            return;
        }

        Console.WriteLine("Available tests:");
        foreach (var t in tests)
            Console.WriteLine($"{t.Id}: {t.Name}");

        int testId = ConsoleHelpers.ReadInt("Test Id: ");
        var testInfo = _testService.GetTestById(testId);

        var results = _statisticsService.GetResultsByTest(testId).ToList();
        if (!results.Any())
        {
            Console.WriteLine("No results yet.");
        }
        else
        {
            Console.WriteLine($"Results for test: {testInfo.Name}");
            foreach (var r in results)
            {
                var student = _studentService.GetStudentById(r.StudentId);
                Console.WriteLine($"{r.StartedAt:g} | {student.Name} | {r.Percent}% ({r.CorrectAnswers}/{r.TotalQuestions})");
            }

            var avg = _statisticsService.GetAveragePercentForTest(testId);
            Console.WriteLine($"\nAverage percent for this test: {avg:F2}%");
        }

        ConsoleHelpers.PressEnter();
    }
}
