namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу со списком читателей библиотеки.
    /// Содержит методы для выбора читателя, создания нового читателя и проверки существования читателя.
    /// </summary>
    public interface IReadersPage
    {
        /// <summary>
        /// Выбирает читателя из списка по его идентификатору и переходит на страницу деталей читателя.
        /// </summary>
        /// <param name="readerId">Идентификатор читателя, которого необходимо выбрать.</param>
        /// <returns>Объект страницы деталей читателя (<see cref="IReaderDetailsPage"/>).</returns>
        IReaderDetailsPage SelectReader(int readerId);

        /// <summary>
        /// Создает нового читателя через пользовательский интерфейс.
        /// </summary>
        /// <param name="email">Адрес электронной почты читателя.</param>
        /// <param name="fullName">Полное имя читателя.</param>
        /// <returns>Объект страницы деталей созданного читателя (<see cref="IReaderDetailsPage"/>).</returns>
        IReaderDetailsPage CreateReader(string email, string fullName);

        /// <summary>
        /// Проверяет, существует ли читатель с указанным адресом электронной почты.
        /// </summary>
        /// <param name="email">Email для проверки.</param>
        /// <returns>
        /// <c>true</c> — если читатель с таким email существует;
        /// <c>false</c> — если читатель не найден.
        /// </returns>
        bool ReaderExists(string email);
    }
}