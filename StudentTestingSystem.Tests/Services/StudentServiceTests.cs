using StudentTestingSystem.BLL.Services;
using StudentTestingSystem.Domain.Entities;
using StudentTestingSystem.Tests.Fakes;
using Xunit;

namespace StudentTestingSystem.Tests.Services;

public class StudentServiceTests
{
    [Fact]
    public void GetOrCreateStudent_CreatesNew_WhenNotExists()
    {
        var repo = new InMemoryStudentRepository();
        var service = new StudentService(repo);

        var student = service.GetOrCreateStudent("Петро");

        Assert.Equal(1, student.Id);
        Assert.Equal("Петро", student.Name);
    }

    [Fact]
    public void GetOrCreateStudent_ReturnsExisting_WhenNameMatches()
    {
        var existing = new Student { Id = 5, Name = "Олена" };
        var repo = new InMemoryStudentRepository(new[] { existing });
        var service = new StudentService(repo);

        var student = service.GetOrCreateStudent("Олена");

        Assert.Equal(5, student.Id);
    }
}
