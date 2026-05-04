using System.ComponentModel.DataAnnotations;  // ← Для валидации

namespace Server.Models;

public enum Priority { LOW, MEDIUM, HIGH }
public enum TaskState { PLANNED, COMPLETED, TRASHED }

public class TaskDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    // 🔍 ВАЛИДАЦИЯ: Название обязательно, от 1 до 200 символов
    [Required(ErrorMessage = "Название задачи обязательно")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Название должно быть от 1 до 200 символов")]
    public string Title { get; set; } = "";

    public string Description { get; set; } = "";

    // 🔍 ВАЛИДАЦИЯ: Приоритет должен быть одним из значений enum
    [RegularExpression("^(LOW|MEDIUM|HIGH)$", ErrorMessage = "Недопустимый приоритет")]
    public Priority Priority { get; set; } = Priority.MEDIUM;

    // 🔍 ВАЛИДАЦИЯ: Дата не может быть отрицательной
    [Range(0, long.MaxValue, ErrorMessage = "Некорректная дата")]
    public long PlannedStart { get; set; }

    public TaskState State { get; set; } = TaskState.PLANNED;
    public string? Owner { get; set; }
    
    // Для корзины
    public bool IsDeleted { get; set; } = false;
}

public class AuthRequest
{
    [Required]
    public string Username { get; set; } = "";
    
    [Required]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль от 6 до 100 символов")]
    public string Password { get; set; } = "";
}