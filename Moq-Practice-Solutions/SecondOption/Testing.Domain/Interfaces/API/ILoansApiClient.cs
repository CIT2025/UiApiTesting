using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API операций выдачи и возврата книг.
    /// Используется для создания записи о выдаче, получения информации о выдаче и возврата книги.
    /// </summary>
    public interface ILoansApiClient
    {
        /// <summary>
        /// Создает запись о выдаче книги читателю.
        /// </summary>
        /// <param name="readerId">Идентификатор читателя, получающего книгу.</param>
        /// <param name="bookId">Идентификатор выдаваемой книги.</param>
        /// <returns>Созданная запись о выдаче с присвоенным идентификатором.</returns>
        Task<Loan> CreateLoanAsync(int readerId, int bookId);

        /// <summary>
        /// Получает запись о выдаче по её уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор записи о выдаче.</param>
        /// <returns>Запись о выдаче с указанным идентификатором, либо null, если запись не найдена.</returns>
        Task<Loan> GetLoanAsync(int id);

        /// <summary>
        /// Оформляет возврат книги по идентификатору записи о выдаче.
        /// </summary>
        /// <param name="loanId">Идентификатор записи о выдаче, которую необходимо закрыть (возврат).</param>
        Task ReturnBookAsync(int loanId);
    }
}