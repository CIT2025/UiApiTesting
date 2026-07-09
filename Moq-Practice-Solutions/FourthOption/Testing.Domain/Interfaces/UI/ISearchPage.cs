using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с результатами поиска доступных номеров гостиницы.
    /// Содержит методы для выбора номера, получения списка доступных номеров и проверки наличия результатов.
    /// </summary>
    public interface ISearchPage
    {
        /// <summary>
        /// Выбирает номер из результатов поиска по его идентификатору и переходит на страницу деталей номера.
        /// </summary>
        /// <param name="roomId">Идентификатор номера, который необходимо выбрать.</param>
        /// <returns>Объект страницы деталей номера (<see cref="IRoomDetailsPage"/>).</returns>
        IRoomDetailsPage SelectRoom(int roomId);

        /// <summary>
        /// Возвращает список номеров, доступных на выбранные даты.
        /// </summary>
        /// <returns>Список объектов <see cref="Room"/>, доступных для бронирования.</returns>
        List<Room> GetAvailableRooms();

        /// <summary>
        /// Проверяет, есть ли доступные номера по текущему запросу.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если есть хотя бы один доступный номер;
        /// <c>false</c> — если номера не найдены.
        /// </returns>
        bool HasResults();
    }
}