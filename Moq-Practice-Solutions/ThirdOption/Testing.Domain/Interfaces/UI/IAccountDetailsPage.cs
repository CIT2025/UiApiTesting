namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с детальной информацией о банковском счете.
    /// Содержит методы для получения информации о счете и перехода к истории транзакций.
    /// </summary>
    public interface IAccountDetailsPage
    {
        /// <summary>
        /// Возвращает имя владельца счета.
        /// </summary>
        /// <returns>Имя владельца счета.</returns>
        string GetOwnerName();

        /// <summary>
        /// Возвращает текущий баланс счета.
        /// </summary>
        /// <returns>Текущий баланс счета.</returns>
        decimal GetBalance();

        /// <summary>
        /// Возвращает валюту счета (например, "RUB", "USD", "EUR").
        /// </summary>
        /// <returns>Валюта счета в виде строки.</returns>
        string GetCurrency();

        /// <summary>
        /// Переходит на страницу истории транзакций по текущему счету.
        /// </summary>
        /// <returns>Объект страницы истории транзакций (<see cref="ITransactionHistoryPage"/>).</returns>
        ITransactionHistoryPage ViewHistory();
    }
}