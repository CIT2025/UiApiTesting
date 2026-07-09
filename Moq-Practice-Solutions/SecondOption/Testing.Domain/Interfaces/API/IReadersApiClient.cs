using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API читателей.
    /// Используется для создания нового читателя и получения информации о читателе.
    /// </summary>
    public interface IReadersApiClient
    {
        /// <summary>
        /// Создает нового читателя в системе.
        /// </summary>
        /// <param name="reader">Данные для создания читателя (email, полное имя).</param>
        /// <returns>Созданный читатель с присвоенным идентификатором.</returns>
        Task<Reader> CreateReaderAsync(Reader reader);

        /// <summary>
        /// Получает читателя по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор читателя.</param>
        /// <returns>Читатель с указанным идентификатором, либо null, если читатель не найден.</returns>
        Task<Reader> GetReaderAsync(int id);
    }
}