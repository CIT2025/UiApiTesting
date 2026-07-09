using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу со списком банковских счетов пользователя.
    /// Содержит методы для выбора счета, получения списка счетов и их количества.
    /// </summary>
    public interface IAccountsPage
    {
        /// <summary>
        /// Выбирает счет из списка по его идентификатору и переходит на страницу деталей счета.
        /// </summary>
        /// <param name="accountId">Идентификатор счета, который необходимо выбрать.</param>
        /// <returns>Объект страницы деталей счета (<see cref="IAccountDetailsPage"/>).</returns>
        IAccountDetailsPage SelectAccount(int accountId);

        /// <summary>
        /// Возвращает список всех счетов, отображаемых на странице.
        /// </summary>
        /// <returns>Список объектов <see cref="Account"/>.</returns>
        List<Account> GetAccounts();

        /// <summary>
        /// Возвращает количество счетов, отображаемых на странице.
        /// </summary>
        /// <returns>Количество счетов.</returns>
        int GetAccountsCount();
    }
}