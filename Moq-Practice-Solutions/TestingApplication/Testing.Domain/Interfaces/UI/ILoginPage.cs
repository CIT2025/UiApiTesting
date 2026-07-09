namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу авторизации в системе управления проектами.
    /// Содержит методы для входа в систему, проверки ошибок и навигации.
    /// </summary>
    public interface ILoginPage
    {
        /// <summary>
        /// Выполняет вход в систему с указанными учетными данными.
        /// </summary>
        /// <param name="email">Адрес электронной почты пользователя.</param>
        /// <param name="password">Пароль пользователя.</param>
        /// <returns>
        /// Объект панели управления (<see cref="IDashboardPage"/>) после успешного входа.
        /// </returns>
        IDashboardPage LoginAs(string email, string password);

        /// <summary>
        /// Проверяет, отображается ли сообщение об ошибке на странице входа.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если сообщение об ошибке отображается;
        /// <c>false</c> — если сообщение отсутствует.
        /// </returns>
        bool IsErrorShown();

        /// <summary>
        /// Открывает страницу авторизации (переходит по URL).
        /// </summary>
        void Open();
    }
}