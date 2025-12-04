using System.Collections.Generic;

namespace Quick_Dish.Requests.Orders
{
    public class AdditionalRequest
    {
        public int IngredientId { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string? Notes { get; set; }
        public List<AdditionalRequest>? Additionals { get; set; }
    }

    public class OrderCreateRequest
    {
        public long UserId { get; set; }
        public long EmployeeId { get; set; }
        public long? DeliveryId { get; set; }
        public int? TableId { get; set; }
        public string OrderType { get; set; } = null!;
        public string? Notes { get; set; }
        public int? PrepTimeMinutes { get; set; }
        public decimal? Discount { get; set; }
        public string? CouponCode { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderStatusUpdateRequest
    {
        public string Status { get; set; } = null!;
    }

    public class CancelOrderRequest
    {
        public long UserId { get; set; }
    }
}
