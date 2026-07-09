namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу оформления заказа.
    /// Содержит методы для подтверждения заказа и проверки валидности формы.
    /// </summary>
    public interface ICheckoutPage
    {
        /// <summary>
        /// Подтверждает оформление заказа и переходит на страницу подтверждения.
        /// </summary>
        /// <returns>Объект страницы подтверждения заказа (<see cref="IConfirmationPage"/>).</returns>
        IConfirmationPage ConfirmOrder();

        /// <summary>
        /// Проверяет, заполнены ли все обязательные поля формы оформления заказа.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если все поля формы заполнены корректно;
        /// <c>false</c> — если есть ошибки валидации.
        /// </returns>
        bool IsCheckoutFormValid();
    }
}