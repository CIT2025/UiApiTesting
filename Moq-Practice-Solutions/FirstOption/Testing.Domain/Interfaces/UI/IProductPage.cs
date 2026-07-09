namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу товара.
    /// Содержит методы для добавления товара в корзину и получения информации о товаре.
    /// </summary>
    public interface IProductPage
    {
        /// <summary>
        /// Добавляет текущий товар в корзину покупок.
        /// </summary>
        /// <returns>Объект страницы корзины (<see cref="ICartPage"/>) после добавления товара.</returns>
        ICartPage AddToCart();

        /// <summary>
        /// Возвращает название текущего товара.
        /// </summary>
        /// <returns>Название товара.</returns>
        string GetProductName();

        /// <summary>
        /// Возвращает цену текущего товара.
        /// </summary>
        /// <returns>Цена товара.</returns>
        decimal GetProductPrice();
    }
}