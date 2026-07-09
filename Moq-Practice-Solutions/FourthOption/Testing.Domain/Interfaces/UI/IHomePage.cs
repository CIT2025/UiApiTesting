namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет главную страницу сайта гостиницы.
    /// Содержит методы для поиска доступных номеров и проверки загрузки страницы.
    /// </summary>
    public interface IHomePage
    {
        /// <summary>
        /// Выполняет поиск доступных номеров на указанные даты.
        /// </summary>
        /// <param name="checkIn">Дата заезда.</param>
        /// <param name="checkOut">Дата выезда.</param>
        /// <returns>Объект страницы результатов поиска (<see cref="ISearchPage"/>).</returns>
        ISearchPage SearchRooms(DateTime checkIn, DateTime checkOut);

        /// <summary>
        /// Проверяет, загружена ли главная страница.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если страница загружена успешно;
        /// <c>false</c> — если страница не загрузилась.
        /// </returns>
        bool IsLoaded();
    }
}