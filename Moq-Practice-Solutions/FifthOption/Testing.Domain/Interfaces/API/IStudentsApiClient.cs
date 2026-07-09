using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API студентов образовательной платформы.
    /// Используется для создания нового студента, получения информации о студенте и удаления студента.
    /// </summary>
    public interface IStudentsApiClient
    {
        /// <summary>
        /// Создает нового студента в системе.
        /// </summary>
        /// <param name="student">Данные для создания студента (email, полное имя).</param>
        /// <returns>Созданный студент с присвоенным идентификатором.</returns>
        Task<Student> CreateStudentAsync(Student student);

        /// <summary>
        /// Получает студента по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор студента.</param>
        /// <returns>Студент с указанным идентификатором, либо null, если студент не найден.</returns>
        Task<Student> GetStudentAsync(int id);

        /// <summary>
        /// Удаляет студента по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор студента для удаления.</param>
        Task DeleteStudentAsync(int id);
    }
}