namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с детальной информацией о задаче.
    /// Содержит методы для редактирования задачи, её удаления и получения информации о задаче.
    /// </summary>
    public interface ITaskDetailsPage
    {
        /// <summary>
        /// Редактирует название задачи.
        /// </summary>
        /// <param name="newTitle">Новое название задачи.</param>
        /// <returns>
        /// Возвращает текущий объект страницы деталей задачи (<see cref="ITaskDetailsPage"/>)
        /// после успешного редактирования.
        /// </returns>
        ITaskDetailsPage EditTask(string newTitle);

        /// <summary>
        /// Удаляет текущую задачу и переходит на страницу списка задач.
        /// </summary>
        /// <returns>Объект страницы списка задач (<see cref="ITaskListPage"/>).</returns>
        ITaskListPage DeleteTask();

        /// <summary>
        /// Возвращает название текущей задачи.
        /// </summary>
        /// <returns>Название задачи.</returns>
        string GetTitle();

        /// <summary>
        /// Возвращает текущий статус задачи.
        /// </summary>
        /// <returns>Статус задачи (например, "New", "InProgress", "Done").</returns>
        string GetStatus();
    }
}