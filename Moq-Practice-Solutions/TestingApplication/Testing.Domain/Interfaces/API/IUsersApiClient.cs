using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API пользователей в системе управления проектами.
    /// Используется для получения информации о конкретном пользователе и списка всех пользователей.
    /// </summary>
    public interface IUsersApiClient
    {
        /// <summary>
        /// Получает пользователя по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор пользователя.</param>
        /// <returns>Пользователь с указанным идентификатором, либо null, если пользователь не найден.</returns>
        Task<User> GetUserAsync(int id);

        /// <summary>
        /// Получает список всех пользователей системы.
        /// </summary>
        /// <returns>Список пользователей. Если пользователи отсутствуют, возвращает пустой список.</returns>
        Task<List<User>> GetUsersAsync();
    }
}