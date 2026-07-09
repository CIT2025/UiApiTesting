namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет бронирование номера в гостинице.
    /// Содержит информацию о госте, датах заезда/выезда, итоговой стоимости и статусе бронирования.
    /// </summary>
    public class Booking
    {
        /// <summary>
        /// Уникальный идентификатор бронирования.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор забронированного номера.
        /// </summary>
        public int RoomId { get; set; }

        /// <summary>
        /// Полное имя гостя, на которого оформлено бронирование.
        /// Не может быть null.
        /// </summary>
        public string GuestName { get; set; } = null!;

        /// <summary>
        /// Адрес электронной почты гостя для отправки уведомлений и подтверждений.
        /// Не может быть null.
        /// </summary>
        public string GuestEmail { get; set; } = null!;

        /// <summary>
        /// Дата заезда (заселения) в номер.
        /// </summary>
        public DateTime CheckInDate { get; set; }

        /// <summary>
        /// Дата выезда (освобождения) из номера.
        /// Должна быть позже даты заезда.
        /// </summary>
        public DateTime CheckOutDate { get; set; }

        /// <summary>
        /// Итоговая стоимость бронирования (рассчитывается на основе цены номера и количества ночей).
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Текущий статус бронирования. По умолчанию "Confirmed" (подтверждено).
        /// Возможные значения: Confirmed, Cancelled, Completed.
        /// </summary>
        public string Status { get; set; } = "Confirmed";
    }
}