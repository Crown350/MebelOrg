namespace MebelOrg.Models
{
    /// <summary>
    /// Товар мебельного магазина. Содержит как идентификаторы связанных
    /// справочников, так и их наименования для удобного отображения в таблице.
    /// </summary>
    public class Product
    {
        public string Article { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public decimal Price { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public int StockQuantity { get; set; }
        public decimal Discount { get; set; }
        public string ImagePath { get; set; }

        /// <summary>Итоговая цена с учётом действующей скидки.</summary>
        public decimal FinalPrice => Price - (Price * Discount / 100m);

        /// <summary>Признак наличия скидки у товара.</summary>
        public bool HasDiscount => Discount > 0;
    }
}
