namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет студента образовательной платформы.
    /// Содержит информацию о студенте и список его зачислений на курсы.
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Уникальный идентификатор студента.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Адрес электронной почты студента.
        /// Используется для авторизации в системе и отправки уведомлений.
        /// Не может быть null.
        /// </summary>
        public string Email { get; set; } = null!;

        /// <summary>
        /// Полное имя студента.
        /// Не может быть null.
        /// </summary>
        public string FullName { get; set; } = null!;

        /// <summary>
        /// Список зачислений студента на курсы.
        /// </summary>
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}