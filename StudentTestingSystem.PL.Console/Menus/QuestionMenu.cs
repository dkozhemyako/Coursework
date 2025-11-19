using System;
using System.Linq;
using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.PL.ConsoleApp;

namespace StudentTestingSystem.PL.ConsoleApp;

public class QuestionMenu
{
    private readonly QuestionService _questionService;

    public QuestionMenu(QuestionService questionService)
    {
        _questionService = questionService;
    }

    public void Show()
    {
        bool back = false;

        while (!back)
        {
            Console.Clear();
            Console.WriteLine("=== Questions ===");
            Console.WriteLine("1. Show all questions");
            Console.WriteLine("2. Add question");
            Console.WriteLine("3. Edit question text");
            Console.WriteLine("4. Delete question");
            Console.WriteLine("5. Manage answers for a question");
            Console.WriteLine("0. Back");
            Console.Write("Your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllQuestions();
                    break;
                case "2":
                    AddQuestion();
                    break;
                case "3":
                    EditQuestionText();
                    break;
                case "4":
                    DeleteQuestion();
                    break;
                case "5":
                    ManageAnswers();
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

    private void ShowAllQuestions()
    {
        Console.Clear();
        Console.WriteLine("=== All questions ===");
        var questions = _questionService.GetAllQuestions().ToList();

        if (!questions.Any())
        {
            Console.WriteLine("No questions yet.");
        }
        else
        {
            foreach (var q in questions)
                Console.WriteLine($"{q.Id}: {q.Text} (answers: {q.Answers.Count})");
        }

        ConsoleHelpers.PressEnter();
    }

    private void AddQuestion()
    {
        Console.Clear();
        Console.Write("Enter question text: ");
        var text = Console.ReadLine() ?? string.Empty;

        var q = _questionService.CreateQuestion(text);
        Console.WriteLine($"Question created. Id={q.Id}");

        ConsoleHelpers.PressEnter();
    }

    private void EditQuestionText()
    {
        Console.Clear();
        ShowAllQuestions();
        int id = ConsoleHelpers.ReadInt("Enter question Id to edit: ");

        Console.Write("New question text: ");
        var newText = Console.ReadLine() ?? string.Empty;

        _questionService.UpdateQuestionText(id, newText);

        ConsoleHelpers.PressEnter("Question updated. Press Enter...");
    }

    private void DeleteQuestion()
    {
        Console.Clear();
        ShowAllQuestions();
        int id = ConsoleHelpers.ReadInt("Enter question Id to delete: ");

        _questionService.DeleteQuestion(id);

        ConsoleHelpers.PressEnter("Question deleted (if it existed). Press Enter...");
    }

    private void ManageAnswers()
    {
        Console.Clear();
        ShowAllQuestions();
        int questionId = ConsoleHelpers.ReadInt("For which question (Id): ");

        bool back = false;
        while (!back)
        {
            Console.Clear();
            var question = _questionService.GetQuestionById(questionId);
            Console.WriteLine($"=== Answers for question {question.Id}: {question.Text} ===");

            var answers = _questionService.GetAnswersForQuestion(questionId).ToList();
            if (!answers.Any())
                Console.WriteLine("No answers yet.");
            else
                foreach (var a in answers)
                    Console.WriteLine($"{a.Id}: [{(a.IsCorrect ? "+" : " ")}] {a.Text}");

            Console.WriteLine();
            Console.WriteLine("1. Add answer");
            Console.WriteLine("2. Edit answer");
            Console.WriteLine("3. Delete answer");
            Console.WriteLine("4. Mark answer as correct");
            Console.WriteLine("0. Back");
            Console.Write("Your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddAnswer(questionId);
                    break;
                case "2":
                    EditAnswer(questionId);
                    break;
                case "3":
                    DeleteAnswer(questionId);
                    break;
                case "4":
                    MarkAnswerCorrect(questionId);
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

    private void AddAnswer(int questionId)
    {
        Console.Write("Answer text: ");
        var text = Console.ReadLine() ?? string.Empty;

        Console.Write("Is this answer correct? (y/n): ");
        var flag = Console.ReadLine();
        bool isCorrect = flag?.Equals("y", StringComparison.OrdinalIgnoreCase) == true;

        _questionService.AddAnswer(questionId, text, isCorrect);
    }

    private void EditAnswer(int questionId)
    {
        int answerId = ConsoleHelpers.ReadInt("Answer Id: ");

        Console.Write("New text: ");
        var newText = Console.ReadLine() ?? string.Empty;

        Console.Write("Is this answer correct? (y/n): ");
        var flag = Console.ReadLine();
        bool isCorrect = flag?.Equals("y", StringComparison.OrdinalIgnoreCase) == true;

        _questionService.UpdateAnswer(questionId, answerId, newText, isCorrect);
    }

    private void DeleteAnswer(int questionId)
    {
        int answerId = ConsoleHelpers.ReadInt("Answer Id to delete: ");
        _questionService.DeleteAnswer(questionId, answerId);
    }

    private void MarkAnswerCorrect(int questionId)
    {
        int answerId = ConsoleHelpers.ReadInt("Answer Id that should be correct: ");
        _questionService.MarkAnswerAsCorrect(questionId, answerId);
    }
}
