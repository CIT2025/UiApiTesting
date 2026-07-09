using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу со списком всех доступных курсов на образовательной платформе.
    /// Содержит методы для выбора курса, получения списка курсов и проверки их наличия.
    /// </summary>
    public interface ICoursesPage
    {
        /// <summary>
        /// Выбирает курс из списка по его идентификатору и переходит на страницу деталей курса.
        /// </summary>
        /// <param name="courseId">Идентификатор курса, который необходимо выбрать.</param>
        /// <returns>Объект страницы деталей курса (<see cref="ICourseDetailsPage"/>).</returns>
        ICourseDetailsPage SelectCourse(int courseId);

        /// <summary>
        /// Возвращает список всех курсов, отображаемых на странице.
        /// </summary>
        /// <returns>Список объектов <see cref="Course"/>.</returns>
        List<Course> GetCourses();

        /// <summary>
        /// Проверяет, есть ли курсы на платформе.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если есть хотя бы один курс;
        /// <c>false</c> — если курсы отсутствуют.
        /// </returns>
        bool HasCourses();
    }
}