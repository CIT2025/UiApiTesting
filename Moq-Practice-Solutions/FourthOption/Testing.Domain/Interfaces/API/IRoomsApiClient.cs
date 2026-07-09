using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API номеров гостиницы.
    /// Используется для получения списка доступных номеров, информации о номере,
    /// создания нового номера и удаления номера.
    /// </summary>
    public interface IRoomsApiClient
    {
        /// <summary>
        /// Получает список номеров, доступных для бронирования в указанный период.
        /// </summary>
        /// <param name="checkIn">Дата заезда.</param>
        /// <param name="checkOut">Дата выезда.</param>
        /// <returns>Список номеров, доступных для бронирования на указанные даты.</returns>
        Task<List<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut);

        /// <summary>
        /// Получает информацию о номере по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор номера.</param>
        /// <returns>Номер с указанным идентификатором, либо null, если номер не найден.</returns>
        Task<Room> GetRoomAsync(int id);

        /// <summary>
        /// Создает новый номер в системе гостиницы.
        /// </summary>
        /// <param name="room">Данные для создания номера (номер, тип, цена, доступность).</param>
        /// <returns>Созданный номер с присвоенным идентификатором.</returns>
        Task<Room> CreateRoomAsync(Room room);

        /// <summary>
        /// Удаляет номер по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор номера для удаления.</param>
        Task DeleteRoomAsync(int id);
    }
}