namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет запрос на создание новой задачи в системе управления проектами.
    /// Используется как DTO (Data Transfer Object) при вызове API для создания задачи.
    /// </summary>
    public class TaskRequest
    {
        /// <summary>
        /// Название или краткое описание задачи.
        /// Обязательное поле. Не может быть null или пустым.
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Идентификатор пользователя, которому назначается задача.
        /// Обязательное поле. Должен существовать в системе.
        /// </summary>
        public int AssignedTo { get; set; }

        /// <summary>
        /// Начальный статус задачи. По умолчанию "New" (новая).
        /// Возможные значения: New, InProgress, Review, Done, Closed.
        /// </summary>
        public string Status { get; set; } = "New";
    }
}