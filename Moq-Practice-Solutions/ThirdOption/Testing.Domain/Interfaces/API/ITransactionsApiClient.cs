using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API банковских транзакций.
    /// Используется для выполнения переводов между счетами и получения истории операций.
    /// </summary>
    public interface ITransactionsApiClient
    {
        /// <summary>
        /// Выполняет перевод средств между двумя счетами.
        /// </summary>
        /// <param name="fromAccountId">Идентификатор счета-отправителя (с которого списываются средства).</param>
        /// <param name="toAccountId">Идентификатор счета-получателя (на который зачисляются средства).</param>
        /// <param name="amount">Сумма перевода. Должна быть положительным числом.</param>
        /// <returns>
        /// Объект выполненной транзакции с присвоенным идентификатором и статусом.
        /// </returns>
        /// <exception cref="InsufficientFundsException">Выбрасывается, если на счете-отправителе недостаточно средств.</exception>
        /// <exception cref="ArgumentException">Выбрасывается при передаче отрицательной суммы или одинаковых счетов.</exception>
        Task<Transaction> TransferAsync(int fromAccountId, int toAccountId, decimal amount);

        /// <summary>
        /// Получает историю всех транзакций по указанному счету.
        /// </summary>
        /// <param name="accountId">Идентификатор счета, для которого запрашивается история.</param>
        /// <returns>
        /// Список транзакций, связанных с указанным счетом (как исходящих, так и входящих).
        /// Если транзакций нет, возвращает пустой список.
        /// </returns>
        Task<List<Transaction>> GetHistoryAsync(int accountId);
    }
}