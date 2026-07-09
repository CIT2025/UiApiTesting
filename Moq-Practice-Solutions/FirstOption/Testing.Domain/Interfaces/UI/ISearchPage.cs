namespace Testing.Domain.Interfaces.UI
{
    /// <summary>
    /// Представляет страницу с результатами поиска товаров.
    /// Содержит методы для выбора товара из результатов и получения информации о найденных товарах.
    /// </summary>
    public interface ISearchPage
    {
        /// <summary>
        /// Выбирает товар из результатов поиска по его идентификатору и переходит на страницу товара.
        /// </summary>
        /// <param name="productId">Идентификатор товара, который необходимо выбрать.</param>
        /// <returns>Объект страницы товара (<see cref="IProductPage"/>).</returns>
        IProductPage SelectProduct(int productId);

        /// <summary>
        /// Проверяет, есть ли результаты поиска.
        /// </summary>
        /// <returns>
        /// <c>true</c> — если найдены товары, соответствующие запросу;
        /// <c>false</c> — если товары не найдены.
        /// </returns>
        bool HasResults();

        /// <summary>
        /// Возвращает количество найденных товаров.
        /// </summary>
        /// <returns>Количество товаров в результатах поиска.</returns>
        int ResultsCount();
    }
}