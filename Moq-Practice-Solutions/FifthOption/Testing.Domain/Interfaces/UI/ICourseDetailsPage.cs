namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с детальной информацией о курсе.
    /// Содержит методы для зачисления на курс, получения информации о курсе и проверки статуса зачисления.
    /// </summary>
    public interface ICourseDetailsPage
    {
        /// <summary>
        /// Выполняет зачисление текущего пользователя на данный курс.
        /// </summary>
        /// <returns>Объект страницы подтверждения (<see cref="IConfirmationPage"/>).</returns>
        IConfirmationPage Enroll();

        /// <summary>
        /// Возвращает название курса.
        /// </summary>
        /// <returns>Название курса.</returns>
        string GetTitle();

        /// <summary>
        /// Возвращает описание курса (содержание, цели, требования).
        /// </summary>
        /// <returns>Описание курса.</returns>
        string GetDescription();

        /// <summary>
        /// Проверяет, зачислен ли текущий пользователь на данный курс.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если пользователь уже зачислен на курс;
        /// <c>false</c> — если пользователь не зачислен.
        /// </returns>
        bool IsEnrolled();
    }
}