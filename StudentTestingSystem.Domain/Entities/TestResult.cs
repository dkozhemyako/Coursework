using System;

namespace StudentTestingSystem.Domain.Entities;

public class TestResult
{
    public int Id { get; set; }                 
    public int StudentId { get; set; }         
    public int TestId { get; set; }            

    public DateTime StartedAt { get; set; }    
    public DateTime FinishedAt { get; set; }    
    public int CorrectAnswers { get; set; }   
    public int TotalQuestions { get; set; }     

    public double Percent { get; set; }         
    public int DurationSeconds { get; set; } 
