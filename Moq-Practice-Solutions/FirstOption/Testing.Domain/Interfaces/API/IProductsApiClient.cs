using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API товаров.
    /// Используется для получения списка товаров и информации о конкретном товаре.
    /// </summary>
    public interface IProductsApiClient
    {
        /// <summary>
        /// Получает список всех доступных товаров.
        /// </summary>
        /// <returns>Список товаров. Если товаров нет, возвращает пустой список.</returns>
        Task<List<Product>> GetProductsAsync();

        /// <summary>
        /// Получает товар по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор товара.</param>
        /// <returns>Товар с указанным идентификатором, либо null, если товар не найден.</returns>
        Task<Product> GetProductAsync(int id);
    }
}