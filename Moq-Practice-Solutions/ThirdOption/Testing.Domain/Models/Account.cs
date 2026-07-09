namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет банковский счет клиента.
    /// Содержит информацию о владельце, текущем балансе и валюте счета.
    /// </summary>
    public class Account
    {
        /// <summary>
        /// Уникальный идентификатор банковского счета.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Полное имя владельца счета.
        /// Не может быть null.
        /// </summary>
        public string OwnerName { get; set; } = null!;

        /// <summary>
        /// Текущий баланс счета.
        /// </summary>
        public decimal Balance { get; set; }

        /// <summary>
        /// Валюта счета. По умолчанию "RUB" (российский рубль).
        /// Возможные значения: RUB, USD, EUR и т.д.
        /// </summary>
        public string Currency { get; set; } = "RUB";
    }
}