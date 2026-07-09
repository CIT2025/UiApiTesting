namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с детальной информацией о номере гостиницы.
    /// Содержит методы для бронирования номера, проверки доступности и получения цены.
    /// </summary>
    public interface IRoomDetailsPage
    {
        /// <summary>
        /// Бронирует номер для указанного гостя.
        /// </summary>
        /// <param name="guestName">Полное имя гостя.</param>
        /// <param name="guestEmail">Адрес электронной почты гостя для отправки подтверждения.</param>
        /// <returns>Объект страницы оформления бронирования (<see cref="IBookingPage"/>).</returns>
        IBookingPage BookRoom(string guestName, string guestEmail);

        /// <summary>
        /// Проверяет, доступен ли номер для бронирования в данный момент.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если номер свободен и доступен для бронирования;
        /// <c>false</c> — если номер уже забронирован.
        /// </returns>
        bool IsAvailable();

        /// <summary>
        /// Возвращает стоимость проживания в номере за одну ночь.
        /// </summary>
        /// <returns>Цена номера за ночь.</returns>
        decimal GetPrice();
    }
}