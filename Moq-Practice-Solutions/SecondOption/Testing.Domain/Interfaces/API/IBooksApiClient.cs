using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API книг.
    /// Используется для получения списка книг, получения информации о конкретной книге,
    /// создания новой книги и удаления книги.
    /// </summary>
    public interface IBooksApiClient
    {
        /// <summary>
        /// Получает список всех книг в библиотеке.
        /// </summary>
        /// <returns>Список книг. Если книги отсутствуют, возвращает пустой список.</returns>
        Task<List<Book>> GetBooksAsync();

        /// <summary>
        /// Получает книгу по её уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор книги.</param>
        /// <returns>Книга с указанным идентификатором, либо null, если книга не найдена.</returns>
        Task<Book> GetBookAsync(int id);

        /// <summary>
        /// Создает новую книгу в системе.
        /// </summary>
        /// <param name="book">Данные для создания книги (название, автор, год издания).</param>
        /// <returns>Созданная книга с присвоенным идентификатором.</returns>
        Task<Book> CreateBookAsync(Book book);

        /// <summary>
        /// Удаляет книгу по её уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор книги.</param>
        Task DeleteBookAsync(int id);
    }
}