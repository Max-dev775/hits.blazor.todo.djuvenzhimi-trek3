namespace LearningPlatform.Models;

public class TestQuestion
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new(); // Варианты ответов
    public int CorrectOptionIndex { get; set; } // Индекс правильного ответа (0, 1 или 2)
}