namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет запись о зачислении студента на курс.
    /// Содержит информацию о студенте, курсе, дате зачисления и статусе.
    /// </summary>
    public class Enrollment
    {
        /// <summary>
        /// Уникальный идентификатор записи о зачислении.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор студента, зачисленного на курс.
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// Идентификатор курса, на который зачислен студент.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Дата зачисления студента на курс.
        /// </summary>
        public DateTime EnrollmentDate { get; set; }

        /// <summary>
        /// Текущий статус зачисления. По умолчанию "Active" (активно).
        /// Возможные значения: Active, Completed, Cancelled.
        /// </summary>
        public string Status { get; set; } = "Active";
    }
}