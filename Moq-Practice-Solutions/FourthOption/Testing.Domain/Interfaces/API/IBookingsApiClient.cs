using Testing.Domain.Models;

namespace Testing.Domain.Interfaces.API
{
    /// <summary>
    /// Предоставляет методы для взаимодействия с API бронирований гостиницы.
    /// Используется для создания нового бронирования, получения информации о бронировании и его отмены.
    /// </summary>
    public interface IBookingsApiClient
    {
        /// <summary>
        /// Создает новое бронирование в системе.
        /// </summary>
        /// <param name="booking">Данные для создания бронирования (гость, даты, номер).</param>
        /// <returns>Созданное бронирование с присвоенным идентификатором.</returns>
        Task<Booking> CreateBookingAsync(Booking booking);

        /// <summary>
        /// Получает информацию о бронировании по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор бронирования.</param>
        /// <returns>Бронирование с указанным идентификатором, либо null, если бронирование не найдено.</returns>
        Task<Booking> GetBookingAsync(int id);

        /// <summary>
        /// Отменяет бронирование по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор бронирования для отмены.</param>
        Task CancelBookingAsync(int id);
    }
}