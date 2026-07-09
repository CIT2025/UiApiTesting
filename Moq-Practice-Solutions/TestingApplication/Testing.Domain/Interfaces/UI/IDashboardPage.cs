namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет главную страницу (панель управления) системы управления проектами.
    /// Содержит методы для навигации по разделам: список задач, профиль пользователя,
    /// а также проверку загрузки страницы.
    /// </summary>
    public interface IDashboardPage
    {
        /// <summary>
        /// Переходит на страницу со списком всех задач.
        /// </summary>
        /// <returns>Объект страницы списка задач (<see cref="ITaskListPage"/>).</returns>
        ITaskListPage GoToTasks();

        /// <summary>
        /// Переходит на страницу профиля текущего пользователя.
        /// </summary>
        /// <returns>Объект страницы профиля (<see cref="IProfilePage"/>).</returns>
        IProfilePage GoToProfile();

        /// <summary>
        /// Проверяет, загружена ли панель управления.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если страница загружена успешно;
        /// <c>false</c> — если страница не загрузилась.
        /// </returns>
        bool IsLoaded();
    }
}