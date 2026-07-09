using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API задач в системе управления проектами.
    /// Используется для получения списка задач, информации о конкретной задаче,
    /// создания новой задачи и удаления задачи.
    /// </summary>
    public interface ITasksApiClient
    {
        /// <summary>
        /// Получает список всех задач в системе.
        /// </summary>
        /// <returns>Список задач. Если задачи отсутствуют, возвращает пустой список.</returns>
        Task<List<Models.Task>> GetTasksAsync();

        /// <summary>
        /// Получает задачу по её уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор задачи.</param>
        /// <returns>Задача с указанным идентификатором, либо null, если задача не найдена.</returns>
        Task<Models.Task> GetTaskAsync(int id);

        /// <summary>
        /// Создает новую задачу в системе.
        /// </summary>
        /// <param name="request">Данные для создания задачи (название, исполнитель, статус).</param>
        /// <returns>Созданная задача с присвоенным идентификатором.</returns>
        Task<Models.Task> CreateTaskAsync(TaskRequest request);

        /// <summary>
        /// Удаляет задачу по её уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор задачи для удаления.</param>
        System.Threading.Tasks.Task DeleteTaskAsync(int id);
    }
}