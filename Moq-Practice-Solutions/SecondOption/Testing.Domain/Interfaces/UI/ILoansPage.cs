namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу управления выдачами книг.
    /// Содержит методы для выдачи книги читателю, возврата книги и проверки активных выдач.
    /// </summary>
    public interface ILoansPage
    {
        /// <summary>
        /// Выдает книгу читателю.
        /// </summary>
        /// <param name="readerId">Идентификатор читателя, которому выдается книга.</param>
        /// <param name="bookId">Идентификатор выдаваемой книги.</param>
        /// <returns>Объект страницы подтверждения операции (<see cref="IConfirmationPage"/>).</returns>
        IConfirmationPage IssueBook(int readerId, int bookId);

        /// <summary>
        /// Оформляет возврат книги по идентификатору записи о выдаче.
        /// </summary>
        /// <param name="loanId">Идентификатор записи о выдаче (LoanId).</param>
        /// <returns>Объект страницы подтверждения операции (<see cref="IConfirmationPage"/>).</returns>
        IConfirmationPage ReturnBook(int loanId);

        /// <summary>
        /// Проверяет, есть ли у читателя активные (не возвращенные) книги.
        /// </summary>
        /// <param name="readerId">Идентификатор читателя.</param>
        /// <returns>
        /// <c>true</c> — если у читателя есть активные выдачи;
        /// <c>false</c> — если все книги возвращены или выдач нет.
        /// </returns>
        bool HasActiveLoans(int readerId);
    }
}