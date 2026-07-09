namespace Testing.Domain.Models
{
    /// <summary>
    /// Представляет банковскую транзакцию — операцию перевода средств между счетами.
    /// Содержит информацию об отправителе, получателе, сумме, дате и статусе.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Уникальный идентификатор транзакции.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор счета, с которого списываются средства (отправитель).
        /// </summary>
        public int FromAccountId { get; set; }

        /// <summary>
        /// Идентификатор счета, на который зачисляются средства (получатель).
        /// </summary>
        public int ToAccountId { get; set; }

        /// <summary>
        /// Сумма перевода.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Дата и время выполнения транзакции.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Текущий статус транзакции. По умолчанию "Pending" (в обработке).
        /// Возможные значения: Pending, Completed, Failed, Cancelled.
        /// </summary>
        public string Status { get; set; } = "Pending";
    }
}