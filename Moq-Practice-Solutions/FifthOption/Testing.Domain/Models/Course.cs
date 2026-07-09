namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет учебный курс на образовательной платформе.
    /// Содержит информацию о курсе: название, описание, продолжительность,
    /// максимальное количество студентов и текущее количество записанных.
    /// </summary>
    public class Course
    {
        /// <summary>
        /// Уникальный идентификатор курса.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название курса.
        /// Не может быть null.
        /// </summary>
        public string Title { get; set; } = null!;

        /// <summary>
        /// Описание курса (содержание, цели, требования).
        /// Не может быть null.
        /// </summary>
        public string Description { get; set; } = null!;

        /// <summary>
        /// Продолжительность курса в часах (или неделях, в зависимости от системы).
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// Максимальное количество студентов, которое может быть зачислено на курс.
        /// </summary>
        public int MaxStudents { get; set; }

        /// <summary>
        /// Текущее количество студентов, зачисленных на курс.
        /// </summary>
        public int EnrolledCount { get; set; }
    }
}