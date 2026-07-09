namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу со списком задач в системе управления проектами.
    /// Содержит методы для выбора задачи, фильтрации по статусу и получения количества задач.
    /// </summary>
    public interface ITaskListPage
    {
        /// <summary>
        /// Выбирает задачу из списка по её идентификатору и переходит на страницу деталей задачи.
        /// </summary>
        /// <param name="id">Идентификатор задачи, которую необходимо выбрать.</param>
        /// <returns>Объект страницы деталей задачи (<see cref="ITaskDetailsPage"/>).</returns>
        ITaskDetailsPage SelectTask(int id);

        /// <summary>
        /// Фильтрует список задач по указанному статусу.
        /// </summary>
        /// <param name="status">Статус для фильтрации (например, "New", "InProgress", "Done").</param>
        /// <returns>Текущий объект страницы списка задач с примененным фильтром (<see cref="ITaskListPage"/>).</returns>
        ITaskListPage FilterByStatus(string status);

        /// <summary>
        /// Возвращает общее количество задач в текущем списке (с учетом примененных фильтров).
        /// </summary>
        /// <returns>Количество задач в списке.</returns>
        int GetTasksCount();
    }
}