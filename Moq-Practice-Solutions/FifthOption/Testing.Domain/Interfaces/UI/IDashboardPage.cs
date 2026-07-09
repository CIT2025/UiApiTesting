namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет главную страницу (панель управления) образовательной платформы.
    /// Содержит методы для навигации по разделам системы: курсы, профиль пользователя,
    /// а также проверку загрузки страницы.
    /// </summary>
    public interface IDashboardPage
    {
        /// <summary>
        /// Переходит на страницу со списком всех доступных курсов.
        /// </summary>
        /// <returns>Объект страницы курсов (<see cref="ICoursesPage"/>).</returns>
        ICoursesPage GoToCourses();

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