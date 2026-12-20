using System;

namespace MebelOrg.Models
{
    /// <summary>
    /// Заказ клиента. Помимо внешних ключей хранит наименования связанных
    /// сущностей для отображения в списке заказов.
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public string PickupPointAddress { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string ReceiptCode { get; set; }
    }
}
