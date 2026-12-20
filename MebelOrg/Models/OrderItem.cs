namespace MebelOrg.Models
{
    /// <summary>
    /// Позиция заказа: товар и его количество в рамках конкретного заказа.
    /// </summary>
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string ProductArticle { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
    }
}
