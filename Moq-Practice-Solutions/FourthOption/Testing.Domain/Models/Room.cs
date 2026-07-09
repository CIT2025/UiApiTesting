namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет номер в гостинице.
    /// Содержит информацию о номере, его типе, стоимости за ночь и доступности.
    /// </summary>
    public class Room
    {
        /// <summary>
        /// Уникальный идентификатор номера.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Номер комнаты (например, "101", "204").
        /// Используется для идентификации номера в системе.
        /// Не может быть null.
        /// </summary>
        public string Number { get; set; } = null!;

        /// <summary>
        /// Тип номера (например, "Standard", "Suite", "Deluxe").
        /// Определяет категорию и уровень комфорта номера.
        /// Не может быть null.
        /// </summary>
        public string Type { get; set; } = null!;

        /// <summary>
        /// Стоимость проживания в номере за одну ночь.
        /// </summary>
        public decimal PricePerNight { get; set; }

        /// <summary>
        /// Указывает, доступен ли номер для бронирования в данный момент.
        /// <c>true</c> — номер свободен и доступен для бронирования;
        /// <c>false</c> — номер занят или недоступен.
        /// </summary>
        public bool IsAvailable { get; set; }
    }
}