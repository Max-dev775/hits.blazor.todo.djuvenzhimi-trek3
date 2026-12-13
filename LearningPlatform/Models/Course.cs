namespace LearningPlatform.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Lesson> Lessons { get; set; } = new();
    public List<TestQuestion> TestQuestions { get; set; } = new();
}