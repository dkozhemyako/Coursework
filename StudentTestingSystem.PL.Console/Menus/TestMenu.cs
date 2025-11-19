using System;
using System.Linq;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.PL.ConsoleApp;

namespace StudentTestingSystem.PL.ConsoleApp;

public class TestMenu
{
    private readonly TestService _testService;
    private readonly QuestionService _questionService;

    public TestMenu(TestService testService, QuestionService questionService)
    {
        _testService = testService;
        _questionService = questionService;
    }

    public void Show()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();
            Console.WriteLine("=== Tests ===");
            Console.WriteLine("1. Show all tests");
            Console.WriteLine("2. Create test");
            Console.WriteLine("3. Rename test");
            Console.WriteLine("4. Change test questions");
            Console.WriteLine("5. Change time per question");
            Console.WriteLine("6. Search tests");
            Console.WriteLine("7. Delete test");
            Console.WriteLine("0. Back");
            Console.Write("Your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllTests();
                    break;
                case "2":
                    CreateTest();
                    break;
                case "3":
                    RenameTest();
                    break;
                case "4":
                    EditTestQuestions();
                    break;
                case "5":
                    EditTestTime();
                    break;
                case "6":
                    SearchTests();
                    break;
                case "7":
                    DeleteTest();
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

    private void ShowAllTests()
    {
        Console.Clear();
        Console.WriteLine("=== All tests ===");
        var tests = _testService.GetAllTests().ToList();

        if (!tests.Any())
        {
            Console.WriteLine("No tests yet.");
        }
        else
        {
            foreach (var t in tests)
                Console.WriteLine($"{t.Id}: {t.Name} (questions: {t.QuestionIds.Count}, time/question: {t.TimePerQuestionSeconds} s)");
        }

        ConsoleHelpers.PressEnter();
    }

    private void CreateTest()
    {
        Console.Clear();
        Console.WriteLine("=== Create test ===");
        Console.Write("Test name: ");
        var name = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("Available questions:");
        var questions = _questionService.GetAllQuestions().ToList();
        if (!questions.Any())
        {
            Console.WriteLine("Create at least one question first.");
            ConsoleHelpers.PressEnter();
            return;
        }

        foreach (var q in questions)
            Console.WriteLine($"{q.Id}: {q.Text}");

        var ids = ConsoleHelpers.ReadIdList("Enter question Ids separated by comma (e.g. 1,2,3): ");

        int time = ConsoleHelpers.ReadInt("Time per question (seconds): ");

        var test = _testService.CreateTest(name, ids, time);
        Console.WriteLine($"Test created. Id={test.Id}");

        ConsoleHelpers.PressEnter();
    }

    private void RenameTest()
    {
        Console.Clear();
        ShowAllTests();
        int id = ConsoleHelpers.ReadInt("Test Id: ");

        Console.Write("New test name: ");
        var newName = Console.ReadLine() ?? string.Empty;

        _testService.UpdateTestName(id, newName);
        ConsoleHelpers.PressEnter("Test updated. Press Enter...");
    }

    private void EditTestQuestions()
    {
        Console.Clear();
        ShowAllTests();
        int id = ConsoleHelpers.ReadInt("Test Id: ");

        Console.WriteLine("Available questions:");
        var questions = _questionService.GetAllQuestions().ToList();
        foreach (var q in questions)
            Console.WriteLine($"{q.Id}: {q.Text}");

        var ids = ConsoleHelpers.ReadIdList("Enter new list of question Ids separated by comma: ");

        _testService.UpdateTestQuestions(id, ids);
        ConsoleHelpers.PressEnter("Test questions updated. Press Enter...");
    }

    private void EditTestTime()
    {
        Console.Clear();
        ShowAllTests();
        int id = ConsoleHelpers.ReadInt("Test Id: ");

        int time = ConsoleHelpers.ReadInt("New time per question (seconds): ");

        _testService.UpdateTimePerQuestion(id, time);
        ConsoleHelpers.PressEnter("Time updated. Press Enter...");
    }

    private void SearchTests()
    {
        Console.Clear();
        Console.Write("Search term: ");
        var term = Console.ReadLine() ?? string.Empty;

        var results = _testService.SearchTests(term).ToList();
        Console.WriteLine("=== Search results ===");
        if (!results.Any())
        {
            Console.WriteLine("Nothing found.");
        }
        else
        {
            foreach (var t in results)
                Console.WriteLine($"{t.Id}: {t.Name}");
        }

        ConsoleHelpers.PressEnter();
    }

    private void DeleteTest()
    {
        Console.Clear();
        ShowAllTests();
        int id = ConsoleHelpers.ReadInt("Test Id to delete: ");

        _testService.DeleteTest(id);
        ConsoleHelpers.PressEnter("Test deleted (if it existed). Press Enter...");
    }
}
