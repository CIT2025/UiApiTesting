namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет главную страницу интернет-магазина.
    /// Содержит методы для проверки загрузки страницы, поиска товаров и проверки авторизации пользователя.
    /// </summary>
    public interface IHomePage
    {
        /// <summary>
        /// Проверяет, загружена ли главная страница.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если страница загружена успешно;
        /// <c>false</c> — если страница не загрузилась.
        /// </returns>
        bool IsLoaded();

        /// <summary>
        /// Выполняет поиск товаров по заданному запросу.
        /// </summary>
        /// <param name="query">Поисковый запрос (название товара).</param>
        /// <returns>Объект страницы результатов поиска (<see cref="ISearchPage"/>).</returns>
        ISearchPage Search(string query);

        /// <summary>
        /// Проверяет, авторизован ли текущий пользователь.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если пользователь авторизован;
        /// <c>false</c> — если пользователь не авторизован.
        /// </returns>
        bool IsUserLoggedIn();
    }
}