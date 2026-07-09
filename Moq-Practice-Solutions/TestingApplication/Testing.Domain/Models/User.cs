namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет пользователя в системе управления проектами.
    /// Содержит основную информацию о пользователе: идентификатор, имя и адрес электронной почты.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Уникальный идентификатор пользователя.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Полное имя пользователя.
        /// Не может быть null.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Адрес электронной почты пользователя.
        /// Используется для авторизации в системе и отправки уведомлений.
        /// Не может быть null.
        /// </summary>
        public string Email { get; set; } = null!;
    }
}