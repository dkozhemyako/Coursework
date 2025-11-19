using System;
using StudentTestingSystem.BLL.Exceptions;
using StudentTestingSystem.BLL.Services;


namespace StudentTestingSystem.PL.ConsoleApp;

public class Application
{
    private readonly StudentMenu _studentMenu;
    private readonly QuestionMenu _questionMenu;
    private readonly TestMenu _testMenu;
    private readonly TestingMenu _testingMenu;
    private readonly StatisticsMenu _statisticsMenu;

    public Application(
        StudentService studentService,
        QuestionService questionService,
        TestService testService,
        TestingService testingService,
        StatisticsService statisticsService)
    {
        _studentMenu = new StudentMenu(studentService);
        _questionMenu = new QuestionMenu(questionService);
        _testMenu = new TestMenu(testService, questionService);
        _testingMenu = new TestingMenu(studentService, testService, testingService);
        _statisticsMenu = new StatisticsMenu(studentService, testService, statisticsService);
    }

    public void Run()
    {
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== Student Testing System ===");
            Console.WriteLine("1. Manage students");
            Console.WriteLine("2. Manage questions");
            Console.WriteLine("3. Manage tests");
            Console.WriteLine("4. Run test");
            Console.WriteLine("5. View statistics");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        _studentMenu.Show();
                        break;
                    case "2":
                        _questionMenu.Show();
                        break;
                    case "3":
                        _testMenu.Show();
                        break;
                    case "4":
                        _testingMenu.Show();
                        break;
                    case "5":
                        _statisticsMenu.Show();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press Enter...");
                        Console.ReadLine();
                        break;
                }
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }
    }
}
