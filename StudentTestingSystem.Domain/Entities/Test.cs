using System.Collections.Generic;

namespace StudentTestingSystem.Domain.Entities;

public class Test
{
    public int Id { get; set; }                         
    public string Name { get; set; } = "";            
    public List<int> QuestionIds { get; set; } = new(); 
    public int TimePerQuestionSeconds { get; set; }    
}
