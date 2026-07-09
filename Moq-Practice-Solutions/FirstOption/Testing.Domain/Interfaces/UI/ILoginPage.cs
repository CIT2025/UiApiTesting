namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу авторизации пользователя.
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
        /// Объект главной страницы (<see cref="IHomePage"/>) после успешного входа.
        /// </returns>
        IHomePage LoginAs(string email, string password);

        /// <summary>
        /// Проверяет, отображается ли сообщение об ошибке на странице входа.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если сообщение об ошибке отображается;
        /// <c>false</c> — если сообщение отсутствует.
        /// </returns>
        bool IsErrorMessageDisplayed();

        /// <summary>
        /// Возвращает текст сообщения об ошибке, отображаемого на странице.
        /// </summary>
        /// <returns>Текст ошибки (например, "Неверный логин или пароль").</returns>
        string GetErrorMessageText();

        /// <summary>
        /// Переходит на страницу авторизации.
        /// </summary>
        void NavigateTo();
    }
}