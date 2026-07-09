namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет позицию (строку) в заказе — отдельный товар с указанием количества и цены.
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Уникальный идентификатор товара.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Количество единиц товара, заказанных клиентом.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Цена за единицу товара на момент оформления заказа.
        /// </summary>
        public decimal Price { get; set; }
    }
}