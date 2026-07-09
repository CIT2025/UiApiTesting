namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет заказ в системе.
    /// Содержит информацию о сумме заказа, его статусе и списке позиций.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Уникальный идентификатор заказа.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Общая сумма заказа.
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Текущий статус заказа. По умолчанию "Pending" (в обработке).
        /// Возможные значения: Pending, Completed, Cancelled.
        /// </summary>
        public string Status { get; set; } = "Pending";

        /// <summary>
        /// Список товаров (позиций), входящих в заказ.
        /// </summary>
        public List<OrderItem> Items { get; set; } = [];
    }
}