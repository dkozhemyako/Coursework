using System;
using System.Linq;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.PL.ConsoleApp;

namespace StudentTestingSystem.PL.ConsoleApp;

public class StudentMenu
{
    private readonly StudentService _studentService;

    public StudentMenu(StudentService studentService)
    {
        _studentService = studentService;
    }

    public void Show()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();
            Console.WriteLine("=== Students ===");
            Console.WriteLine("1. Show all students");
            Console.WriteLine("2. Add student");
            Console.WriteLine("0. Back");
            Console.Write("Your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowStudents();
                    break;
                case "2":
                    AddStudent();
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

    private void ShowStudents()
    {
        Console.Clear();
        Console.WriteLine("=== Student list ===");
        var students = _studentService.GetAllStudents().ToList();

        if (!students.Any())
        {
            Console.WriteLine("No students yet.");
        }
        else
        {
            foreach (var s in students)
                Console.WriteLine($"{s.Id}: {s.Name}");
        }

        ConsoleHelpers.PressEnter();
    }

    private void AddStudent()
    {
        Console.Clear();
        Console.Write("Enter student name: ");
        var name = Console.ReadLine() ?? string.Empty;

        var student = _studentService.GetOrCreateStudent(name);
        Console.WriteLine($"Student created/loaded: Id={student.Id}, Name={student.Name}");

        ConsoleHelpers.PressEnter();
    }
}
