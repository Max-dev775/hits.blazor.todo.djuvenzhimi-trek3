using LearningPlatform.Data;
using LearningPlatform.Models;

namespace LearningPlatform.Services;

public class CourseService
{
    public List<Course> Courses { get; } = new();
    public List<ApplicationUser> Users { get; } = new();
    public Dictionary<string, List<int>> UserProgress { get; } = new(); // Словарь для прогресса пользователя
    public Dictionary<string, int> UserCounters { get; } = new(); // Словарь для счетчика

    public CourseService()
    {
        // Создаем стартовый тестовый курс
        var course = new Course
        {
            Id = 1,
            Title = "Основы программирования",
            Description = "Вводный курс для начинающих",
            Lessons = new List<Lesson>
            {
                new Lesson { Id = 1, CourseId = 1, Title = "Урок 1: Введение", Content = "Добро пожаловать в мир программирования!" },
                new Lesson { Id = 2, CourseId = 1, Title = "Урок 2: Переменные", Content = "Переменная — это ячейка памяти." }
            },
            TestQuestions = new List<TestQuestion>
            {
                new TestQuestion
                {
                    Id = 1,
                    Question = "Что такое переменная?",
                    Options = new() { "Ячейка памяти", "Функция", "Цикл" },
                    CorrectOptionIndex = 0
                },
                new TestQuestion
                {
                    Id = 2,
                    Question = "Какой тип данных хранит текст?",
                    Options = new() { "int", "string", "bool" },
                    CorrectOptionIndex = 1
                }
            }
        };
        Courses.Add(course);
    }

    // Учим запоминать прогресс
    public List<int> GetCompletedLessons(string email)
    {
        if (string.IsNullOrEmpty(email)) return new List<int>();
        if (!UserProgress.ContainsKey(email))
            UserProgress[email] = new List<int>();
        return UserProgress[email];
    }

    public void MarkLessonCompleted(string email, int lessonId)
    {
        if (string.IsNullOrEmpty(email)) return;
        var completed = GetCompletedLessons(email);
        if (!completed.Contains(lessonId))
        {
            completed.Add(lessonId);
        }
    }

    // Запоминаем число в вкладке Counter
    public int GetCounter(string email)
    {
        if (string.IsNullOrEmpty(email)) return 0;
        if (!UserCounters.ContainsKey(email))
            UserCounters[email] = 0;
        return UserCounters[email];
    }

    public void IncrementCounter(string email)
    {
        if (string.IsNullOrEmpty(email)) return;
        UserCounters[email] = GetCounter(email) + 1;
    }
}