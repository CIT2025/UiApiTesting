namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет товар в системе интернет-магазина.
    /// Содержит основную информацию о товаре: идентификатор, название и цену.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Уникальный идентификатор товара.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название товара.
        /// Не может быть null.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Цена товара за единицу.
        /// </summary>
        public decimal Price { get; set; }
    }
}