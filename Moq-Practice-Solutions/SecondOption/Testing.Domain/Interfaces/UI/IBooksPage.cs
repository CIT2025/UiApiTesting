namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу со списком книг в библиотеке.
    /// Содержит методы для выбора книги, создания новой книги и проверки существования книги.
    /// </summary>
    public interface IBooksPage
    {
        /// <summary>
        /// Выбирает книгу из списка по её идентификатору и переходит на страницу деталей книги.
        /// </summary>
        /// <param name="bookId">Идентификатор книги, которую необходимо выбрать.</param>
        /// <returns>Объект страницы деталей книги (<see cref="IBookDetailsPage"/>).</returns>
        IBookDetailsPage SelectBook(int bookId);

        /// <summary>
        /// Создает новую книгу через пользовательский интерфейс.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания книги.</param>
        /// <returns>Объект страницы деталей созданной книги (<see cref="IBookDetailsPage"/>).</returns>
        IBookDetailsPage CreateBook(string title, string author, int year);

        /// <summary>
        /// Проверяет, существует ли книга с указанным названием в библиотеке.
        /// </summary>
        /// <param name="title">Название книги для проверки.</param>
        /// <returns>
        /// <c>true</c> — если книга с таким названием существует;
        /// <c>false</c> — если книга не найдена.
        /// </returns>
        bool BookExists(string title);
    }
}