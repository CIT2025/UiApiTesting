namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет запись о выдаче книги читателю.
    /// Содержит информацию о факте выдачи и возврата книги.
    /// </summary>
    public class Loan
    {
        /// <summary>
        /// Уникальный идентификатор записи о выдаче.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор читателя, которому выдана книга.
        /// </summary>
        public int ReaderId { get; set; }

        /// <summary>
        /// Идентификатор выданной книги.
        /// </summary>
        public int BookId { get; set; }

        /// <summary>
        /// Дата выдачи книги.
        /// </summary>
        public DateTime LoanDate { get; set; }

        /// <summary>
        /// Дата возврата книги. Может быть null, если книга еще не возвращена.
        /// </summary>
        public DateTime? ReturnDate { get; set; }
    }
}