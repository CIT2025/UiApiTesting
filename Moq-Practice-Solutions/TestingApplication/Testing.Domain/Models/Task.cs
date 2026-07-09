namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет задачу в системе управления проектами.
    /// Содержит информацию о задаче: идентификатор, название, статус и назначенного исполнителя.
    /// </summary>
    public class Task
    {
        /// <summary>
        /// Уникальный идентификатор задачи.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название или краткое описание задачи.
        /// Не может быть null.
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Текущий статус выполнения задачи. По умолчанию "New" (новая).
        /// Возможные значения: New, InProgress, Review, Done, Closed.
        /// </summary>
        public string Status { get; set; } = "New";

        /// <summary>
        /// Идентификатор пользователя, которому назначена задача.
        /// </summary>
        public int AssignedTo { get; set; }
    }
}