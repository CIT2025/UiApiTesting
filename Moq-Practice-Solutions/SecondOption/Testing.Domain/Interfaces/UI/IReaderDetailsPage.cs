using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с детальной информацией о читателе.
    /// Содержит методы для получения личных данных читателя и списка его активных выдач.
    /// </summary>
    public interface IReaderDetailsPage
    {
        /// <summary>
        /// Возвращает полное имя читателя.
        /// </summary>
        /// <returns>Полное имя читателя.</returns>
        string GetFullName();

        /// <summary>
        /// Возвращает адрес электронной почты читателя.
        /// </summary>
        /// <returns>Email читателя.</returns>
        string GetEmail();

        /// <summary>
        /// Возвращает список активных (не возвращенных) выдач читателя.
        /// </summary>
        /// <returns>Список объектов <see cref="Loan"/>, представляющих активные выдачи.</returns>
        List<Loan> GetActiveLoans();

        /// <summary>
        /// Проверяет, загружена ли страница с деталями читателя.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если страница загружена успешно;
        /// <c>false</c> — если страница не загрузилась.
        /// </returns>
        bool IsLoaded();
    }
}