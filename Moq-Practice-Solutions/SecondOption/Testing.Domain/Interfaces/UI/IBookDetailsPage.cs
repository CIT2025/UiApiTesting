namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с детальной информацией о книге.
    /// Содержит методы для получения информации о книге и проверки её состояния.
    /// </summary>
    public interface IBookDetailsPage
    {
        /// <summary>
        /// Возвращает название книги.
        /// </summary>
        /// <returns>Название книги.</returns>
        string GetTitle();

        /// <summary>
        /// Возвращает автора книги.
        /// </summary>
        /// <returns>Автор книги.</returns>
        string GetAuthor();

        /// <summary>
        /// Проверяет, доступна ли книга для выдачи.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если книга доступна для выдачи;
        /// <c>false</c> — если книга уже выдана другому читателю.
        /// </returns>
        bool IsAvailable();

        /// <summary>
        /// Проверяет, загружена ли страница с деталями книги.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если страница загружена успешно;
        /// <c>false</c> — если страница не загрузилась.
        /// </returns>
        bool IsLoaded();
    }
}