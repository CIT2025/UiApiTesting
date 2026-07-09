namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу корзины покупок.
    /// Содержит методы для получения информации о корзине и перехода к оформлению заказа.
    /// </summary>
    public interface ICartPage
    {
        /// <summary>
        /// Переходит к оформлению заказа.
        /// </summary>
        /// <returns>Объект страницы оформления заказа (<see cref="ICheckoutPage"/>).</returns>
        ICheckoutPage ProceedToCheckout();

        /// <summary>
        /// Возвращает количество товаров в корзине.
        /// </summary>
        /// <returns>Количество позиций (товаров) в корзине.</returns>
        int GetItemsCount();

        /// <summary>
        /// Возвращает общую сумму корзины.
        /// </summary>
        /// <returns>Общая стоимость всех товаров в корзине.</returns>
        decimal GetTotal();
    }
}