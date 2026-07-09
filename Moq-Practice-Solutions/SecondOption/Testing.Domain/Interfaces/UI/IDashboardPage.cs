namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет главную страницу (панель управления) библиотечной системы.
    /// Содержит методы для навигации по разделам системы: читатели, книги, выдачи.
    /// </summary>
    public interface IDashboardPage
    {
        /// <summary>
        /// Переходит на страницу управления читателями.
        /// </summary>
        /// <returns>Объект страницы читателей (<see cref="IReadersPage"/>).</returns>
        IReadersPage GoToReaders();

        /// <summary>
        /// Переходит на страницу управления книгами.
        /// </summary>
        /// <returns>Объект страницы книг (<see cref="IBooksPage"/>).</returns>
        IBooksPage GoToBooks();

        /// <summary>
        /// Переходит на страницу управления выдачами книг.
        /// </summary>
        /// <returns>Объект страницы выдач (<see cref="ILoansPage"/>).</returns>
        ILoansPage GoToLoans();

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