using System;
using System.Collections.Generic;
using System.Linq;
using StudentTestingSystem.BLL.Exceptions;
using StudentTestingSystem.DAL.Interfaces;
using StudentTestingSystem.Domain.Entities;

namespace StudentTestingSystem.BLL.Services;

public class QuestionService
{
    private readonly IQuestionRepository _questionRepository;

    public QuestionService(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public IEnumerable<Question> GetAllQuestions()
    {
        return _questionRepository.GetAll();
    }

    public Question GetQuestionById(int id)
    {
        var question = _questionRepository.GetById(id);
        if (question == null)
            throw new ValidationException($"Питання з Id={id} не знайдено.");

        return question;
    }

    public Question CreateQuestion(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ValidationException("Текст питання не може бути порожнім.");

        var questions = _questionRepository.GetAll().ToList();
        int newId = questions.Any() ? questions.Max(q => q.Id) + 1 : 1;

        var question = new Question
        {
            Id = newId,
            Text = text.Trim(),
            Answers = new List<Answer>()
        };

        _questionRepository.Add(question);
        return question;
    }

    public void UpdateQuestionText(int id, string newText)
    {
        if (string.IsNullOrWhiteSpace(newText))
            throw new ValidationException("Текст питання не може бути порожнім.");

        var question = GetQuestionById(id);
        question.Text = newText.Trim();

        _questionRepository.Update(question);
    }

    public void DeleteQuestion(int id)
    {
        _questionRepository.Delete(id);
    }


    public IEnumerable<Answer> GetAnswersForQuestion(int questionId)
    {
        var question = GetQuestionById(questionId);
        return question.Answers;
    }

    public void AddAnswer(int questionId, string text, bool isCorrect)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ValidationException("Текст відповіді не може бути порожнім.");

        var question = GetQuestionById(questionId);

        int newId = question.Answers.Any()
            ? question.Answers.Max(a => a.Id) + 1
            : 1;

        if (isCorrect && question.Answers.Any(a => a.IsCorrect))
            throw new ValidationException("У питання вже є правильна відповідь. Спочатку змініть існуючу або зніміть позначку.");

        var answer = new Answer
        {
            Id = newId,
            Text = text.Trim(),
            IsCorrect = isCorrect
        };

        question.Answers.Add(answer);
        _questionRepository.Update(question);
    }

    public void UpdateAnswer(int questionId, int answerId, string newText, bool isCorrect)
    {
        if (string.IsNullOrWhiteSpace(newText))
            throw new ValidationException("Текст відповіді не може бути порожнім.");

        var question = GetQuestionById(questionId);
        var answer = question.Answers.FirstOrDefault(a => a.Id == answerId);

        if (answer == null)
            throw new ValidationException($"Відповідь з Id={answerId} не знайдено.");

        if (isCorrect && question.Answers.Any(a => a.IsCorrect && a.Id != answerId))
            throw new ValidationException("У питання вже є інша правильна відповідь.");

        answer.Text = newText.Trim();
        answer.IsCorrect = isCorrect;

        _questionRepository.Update(question);
    }

    public void DeleteAnswer(int questionId, int answerId)
    {
        var question = GetQuestionById(questionId);
        var answer = question.Answers.FirstOrDefault(a => a.Id == answerId);

        if (answer == null)
            throw new ValidationException($"Відповідь з Id={answerId} не знайдено.");

        question.Answers.Remove(answer);
        _questionRepository.Update(question);
    }

    public void MarkAnswerAsCorrect(int questionId, int answerId)
    {
        var question = GetQuestionById(questionId);
        var answer = question.Answers.FirstOrDefault(a => a.Id == answerId);

        if (answer == null)
            throw new ValidationException($"Відповідь з Id={answerId} не знайдено.");

        foreach (var a in question.Answers)
        {
            a.IsCorrect = (a.Id == answerId);
        }

        _questionRepository.Update(question);
    }
}
