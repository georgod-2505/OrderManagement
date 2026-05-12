namespace OrderManagement.Application.DTOs
{

    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerFullName { get; set; } = string.Empty;
        public string CreatedByUsername { get; set; } = string.Empty;
        public List<OrderLineDto> OrderLines { get; set; } = new();
        public decimal TotalValue => OrderLines.Sum(ol => ol.LineTotal);
    }
}