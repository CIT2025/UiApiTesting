namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет книгу в библиотечной системе.
    /// Содержит информацию о книге: идентификатор, название, автор, год издания и доступность.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Уникальный идентификатор книги.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название книги.
        /// Не может быть null.
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Автор книги.
        /// Не может быть null.
        /// </summary>
        public string Author { get; set; } = null!;

        /// <summary>
        /// Год издания книги.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Указывает, доступна ли книга для выдачи.
        /// <c>true</c> — книга доступна; <c>false</c> — книга выдана другому читателю.
        /// </summary>
        public bool IsAvailable { get; set; }
    }
}