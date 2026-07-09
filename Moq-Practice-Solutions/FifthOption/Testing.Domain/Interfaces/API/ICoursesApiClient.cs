using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API курсов образовательной платформы.
    /// Используется для получения списка курсов, информации о конкретном курсе,
    /// создания нового курса и удаления курса.
    /// </summary>
    public interface ICoursesApiClient
    {
        /// <summary>
        /// Получает список всех доступных курсов.
        /// </summary>
        /// <returns>Список курсов. Если курсы отсутствуют, возвращает пустой список.</returns>
        Task<List<Course>> GetCoursesAsync();

        /// <summary>
        /// Получает курс по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор курса.</param>
        /// <returns>Курс с указанным идентификатором, либо null, если курс не найден.</returns>
        Task<Course> GetCourseAsync(int id);

        /// <summary>
        /// Создает новый курс в системе.
        /// </summary>
        /// <param name="course">Данные для создания курса (название, описание, длительность).</param>
        /// <returns>Созданный курс с присвоенным идентификатором.</returns>
        Task<Course> CreateCourseAsync(Course course);

        /// <summary>
        /// Удаляет курс по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор курса для удаления.</param>
        Task DeleteCourseAsync(int id);
    }
}