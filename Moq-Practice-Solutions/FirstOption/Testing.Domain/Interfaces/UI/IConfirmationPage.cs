namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу подтверждения заказа.
    /// Содержит методы для получения информации о подтвержденном заказе.
    /// </summary>
    public interface IConfirmationPage
    {
        /// <summary>
        /// Возвращает номер подтвержденного заказа.
        /// </summary>
        /// <returns>Номер заказа в виде строки.</returns>
        string GetOrderNumber();

        /// <summary>
        /// Возвращает итоговую сумму подтвержденного заказа.
        /// </summary>
        /// <returns>Итоговая стоимость заказа.</returns>
        decimal GetTotalAmount();

        /// <summary>
        /// Проверяет, был ли заказ успешно подтвержден.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если заказ подтвержден успешно;
        /// <c>false</c> — если подтверждение не выполнено.
        /// </returns>
        bool IsOrderConfirmed();
    }
}