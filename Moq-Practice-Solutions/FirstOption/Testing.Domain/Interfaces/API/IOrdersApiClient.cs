using System;
using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API заказов.
    /// Используется для создания, получения и удаления заказов.
    /// </summary>
    public interface IOrdersApiClient
    {
        /// <summary>
        /// Создает новый заказ на основе переданного запроса.
        /// </summary>
        /// <param name="request">Данные для создания заказа (пользователь, товар, количество).</param>
        /// <returns>Созданный заказ с присвоенным идентификатором.</returns>
        Task<Order> CreateOrderAsync(OrderRequest request);

        /// <summary>
        /// Получает заказ по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор заказа.</param>
        /// <returns>Заказ с указанным идентификатором, либо null, если заказ не найден.</returns>
        Task<Order> GetOrderAsync(int id);

        /// <summary>
        /// Удаляет заказ по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор заказа.</param>
        Task DeleteOrderAsync(int id);
    }
}