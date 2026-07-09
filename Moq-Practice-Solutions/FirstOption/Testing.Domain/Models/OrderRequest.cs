namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет запрос на создание нового заказа.
    /// Используется как DTO (Data Transfer Object) при вызове API для создания заказа.
    /// </summary>
    public class OrderRequest
    {
        /// <summary>
        /// Уникальный идентификатор пользователя, оформляющего заказ.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Уникальный идентификатор заказываемого товара.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Количество единиц товара, которое необходимо заказать.
        /// Должно быть положительным числом.
        /// </summary>
        public int Quantity { get; set; }
    }
}