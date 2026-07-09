using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API зачислений студентов на курсы.
    /// Используется для зачисления студента, получения информации о зачислении и его отмены.
    /// </summary>
    public interface IEnrollmentsApiClient
    {
        /// <summary>
        /// Зачисляет студента на указанный курс.
        /// </summary>
        /// <param name="studentId">Идентификатор студента, которого необходимо зачислить.</param>
        /// <param name="courseId">Идентификатор курса, на который зачисляется студент.</param>
        /// <returns>
        /// Запись о зачислении с присвоенным идентификатором и статусом "Active".
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Выбрасывается, если студент уже зачислен на этот курс или курс переполнен.
        /// </exception>
        Task<Enrollment> EnrollStudentAsync(int studentId, int courseId);

        /// <summary>
        /// Получает запись о зачислении по её уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор записи о зачислении.</param>
        /// <returns>Запись о зачислении с указанным идентификатором, либо null, если запись не найдена.</returns>
        Task<Enrollment> GetEnrollmentAsync(int id);

        /// <summary>
        /// Отменяет зачисление студента на курс по идентификатору записи о зачислении.
        /// </summary>
        /// <param name="id">Идентификатор записи о зачислении для отмены.</param>
        Task CancelEnrollmentAsync(int id);
    }
}