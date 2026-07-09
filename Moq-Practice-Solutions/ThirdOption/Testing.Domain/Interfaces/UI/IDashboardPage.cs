namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет главную страницу (панель управления) интернет-банка.
    /// Содержит методы для навигации по разделам системы: переводы, счета,
    /// а также для получения баланса и проверки загрузки страницы.
    /// </summary>
    public interface IDashboardPage
    {
        /// <summary>
        /// Переходит на страницу выполнения перевода средств.
        /// </summary>
        /// <returns>Объект страницы перевода (<see cref="ITransferPage"/>).</returns>
        ITransferPage GoToTransfer();

        /// <summary>
        /// Переходит на страницу со списком счетов пользователя.
        /// </summary>
        /// <returns>Объект страницы счетов (<see cref="IAccountsPage"/>).</returns>
        IAccountsPage GoToAccounts();

        /// <summary>
        /// Получает текущий баланс счета по его идентификатору.
        /// </summary>
        /// <param name="accountId">Идентификатор счета.</param>
        /// <returns>Текущий баланс счета.</returns>
        decimal GetBalance(int accountId);

        /// <summary>
        /// Проверяет, загружена ли панель управления.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если страница загружена успешно;
        /// <c>false</c> — если страница не загрузилась.
        /// </returns>
        bool IsLoaded();
    }
}