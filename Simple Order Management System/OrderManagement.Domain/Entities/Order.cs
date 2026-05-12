using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Draft;
        public string Notes { get; set; } = string.Empty;
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        
        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;
        public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
        public decimal TotalValue => OrderLines.Sum(ol => ol.LineTotal);
    }
}
