using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API банковских счетов.
    /// Используется для получения информации о счете, создания нового счета,
    /// удаления счета и проверки текущего баланса.
    /// </summary>
    public interface IAccountsApiClient
    {
        /// <summary>
        /// Получает информацию о банковском счете по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор счета.</param>
        /// <returns>Объект счета с указанным идентификатором, либо null, если счет не найден.</returns>
        Task<Account> GetAccountAsync(int id);

        /// <summary>
        /// Создает новый банковский счет.
        /// </summary>
        /// <param name="account">Данные для создания счета (владелец, начальный баланс, валюта).</param>
        /// <returns>Созданный счет с присвоенным идентификатором.</returns>
        Task<Account> CreateAccountAsync(Account account);

        /// <summary>
        /// Удаляет банковский счет по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор счета для удаления.</param>
        Task DeleteAccountAsync(int id);

        /// <summary>
        /// Получает текущий баланс счета по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор счета.</param>
        /// <returns>Текущий баланс счета.</returns>
        Task<decimal> GetBalanceAsync(int id);
    }
}