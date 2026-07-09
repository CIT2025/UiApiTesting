namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет читателя библиотеки.
    /// Содержит основную информацию о читателе: идентификатор, адрес электронной почты и полное имя.
    /// </summary>
    public class Reader
    {
        /// <summary>
        /// Уникальный идентификатор читателя.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Адрес электронной почты читателя.
        /// Используется для авторизации в системе и отправки уведомлений.
        /// Не может быть null.
        /// </summary>
        public string Email { get; set; } = null!;

        /// <summary>
        /// Полное имя читателя.
        /// Не может быть null.
        /// </summary>
        public string FullName { get; set; } = null!;
    }
}