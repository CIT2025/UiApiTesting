namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу профиля пользователя в системе управления проектами.
    /// Содержит методы для получения имени пользователя и списка назначенных ему задач.
    /// </summary>
    public interface IProfilePage
    {
        /// <summary>
        /// Возвращает полное имя текущего пользователя.
        /// </summary>
        /// <returns>Имя пользователя.</returns>
        string GetUserName();

        /// <summary>
        /// Возвращает список задач, назначенных текущему пользователю.
        /// </summary>
        /// <returns>Список объектов <see cref="Task"/>, назначенных пользователю.</returns>
        List<Task> GetAssignedTasks();
    }
}