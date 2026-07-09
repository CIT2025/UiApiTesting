namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу выполнения перевода средств между счетами.
    /// Содержит методы для выполнения перевода, проверки валидности формы и получения сообщений об ошибках.
    /// </summary>
    public interface ITransferPage
    {
        /// <summary>
        /// Выполняет перевод средств между двумя счетами.
        /// </summary>
        /// <param name="fromAccountId">Идентификатор счета-отправителя.</param>
        /// <param name="toAccountId">Идентификатор счета-получателя.</param>
        /// <param name="amount">Сумма перевода.</param>
        /// <returns>Объект страницы подтверждения (<see cref="IConfirmationPage"/>).</returns>
        IConfirmationPage ExecuteTransfer(int fromAccountId, int toAccountId, decimal amount);

        /// <summary>
        /// Проверяет, заполнены ли все обязательные поля формы перевода корректно.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если форма валидна;
        /// <c>false</c> — если есть ошибки (например, отрицательная сумма, одинаковые счета).
        /// </returns>
        bool IsFormValid();

        /// <summary>
        /// Возвращает текст сообщения об ошибке, если форма невалидна.
        /// </summary>
        /// <returns>Текст ошибки (например, "Недостаточно средств", "Сумма должна быть положительной").</returns>
        string GetErrorMessage();
    }
}