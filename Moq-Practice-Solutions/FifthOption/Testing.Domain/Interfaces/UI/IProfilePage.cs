using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу профиля пользователя (студента) на образовательной платформе.
    /// Содержит методы для получения списка курсов, на которые зачислен студент,
    /// проверки зачисления на конкретный курс и получения имени пользователя.
    /// </summary>
    public interface IProfilePage
    {
        /// <summary>
        /// Возвращает список курсов, на которые зачислен текущий студент.
        /// </summary>
        /// <returns>Список объектов <see cref="Course"/>, на которые студент зачислен.</returns>
        List<Course> GetMyCourses();

        /// <summary>
        /// Проверяет, зачислен ли студент на указанный курс.
        /// </summary>
        /// <param name="courseId">Идентификатор курса для проверки.</param>
        /// <returns>
        /// <c>true</c> — если студент зачислен на курс;
        /// <c>false</c> — если студент не зачислен на курс.
        /// </returns>
        bool IsEnrolledInCourse(int courseId);

        /// <summary>
        /// Возвращает полное имя студента, отображаемое в профиле.
        /// </summary>
        /// <returns>Полное имя студента.</returns>
        string GetFullName();
    }
}