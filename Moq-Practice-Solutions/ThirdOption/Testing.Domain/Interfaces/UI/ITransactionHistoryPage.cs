using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с историей транзакций по банковскому счету.
    /// Содержит методы для получения списка транзакций и проверки их наличия.
    /// </summary>
    public interface ITransactionHistoryPage
    {
        /// <summary>
        /// Возвращает список всех транзакций по счету.
        /// </summary>
        /// <returns>Список объектов <see cref="Transaction"/>.</returns>
        List<Transaction> GetTransactions();

        /// <summary>
        /// Проверяет, есть ли транзакции в истории.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если есть хотя бы одна транзакция;
        /// <c>false</c> — если история пуста.
        /// </returns>
        bool HasTransactions();

        /// <summary>
        /// Возвращает количество транзакций в истории.
        /// </summary>
        /// <returns>Количество транзакций.</returns>
        int GetTransactionsCount();
    }
}