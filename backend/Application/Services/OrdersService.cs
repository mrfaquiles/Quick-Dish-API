using Microsoft.EntityFrameworkCore;
using Quick_Dish.Models;
using Quick_Dish.Requests.Orders;

namespace Quick_Dish.Application.Services
{
    public interface IOrdersService
    {
        Task<IEnumerable<Order>> GetOrders(int? categoryId, string? search);
        Task<Order?> GetOrder(long id);
        Task<IEnumerable<Order>> GetByUser(long userId);
        Task<Order> CreateAsync(OrderCreateRequest request);
        Task<Order?> UpdateStatusAsync(long id, string newStatus);
        Task<Order?> CancelAsync(long id, long userId);
    }

    public class OrdersService : IOrdersService
    {
        private static readonly HashSet<string> AllowedOrderTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "dine-in", "delivery", "takeout"
        };

        private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "pending", "confirmed", "preparing", "ready", "delivered", "cancelled", "completed"
        };

        private readonly DemoDbContext _context;

        public OrdersService(DemoDbContext context)
        {
            _context = context;
        }

        private IQueryable<Order> QueryWithIncludes()
        {
            return _context.Orders
                .AsNoTracking()
                .Where(o => o.DeletedAt == null)
                .Include(o => o.User)
                .Include(o => o.Employee)
                .Include(o => o.Delivery)
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Additionals)
                        .ThenInclude(a => a.Ingredient);
        }

        // Lightweight query for list views (no items/additionals).
        private IQueryable<Order> QueryForList()
        {
            return _context.Orders
                .AsNoTracking()
                .Where(o => o.DeletedAt == null)
                .Include(o => o.User)
                .Include(o => o.Employee)
                .Include(o => o.Delivery)
                .Include(o => o.Table);
        }

        public async Task<IEnumerable<Order>> GetOrders(int? categoryId, string? search)
        {
            // Use lightweight query for list to reduce load time.
            var query = QueryForList();

            if (categoryId.HasValue)
                query = query.Where(o => o.OrderItems.Any(oi => oi.Product.CategoryId == categoryId.Value));

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = long.TryParse(search, out var idSearch)
                    ? query.Where(o => o.Id == idSearch)
                    : query.Where(o => EF.Functions.Like(o.User.Name, $"%{search}%"));
            }

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .ToListAsync();
        }

        public async Task<Order?> GetOrder(long id)
        {
            return await QueryWithIncludes().FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetByUser(long userId)
        {
            return await QueryWithIncludes()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order> CreateAsync(OrderCreateRequest request)
        {
            ValidateOrderRequest(request);
            await EnsureProductsExist(request);
            await EnsureAdditionalsExist(request);

            var order = await SaveOrder(request);
            return order;
        }

        public async Task<Order?> UpdateStatusAsync(long id, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new InvalidOperationException("Invalid status.");

            var normalized = newStatus.ToLowerInvariant();
            if (!AllowedStatuses.Contains(normalized))
                throw new InvalidOperationException($"Invalid status: {newStatus}");

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.DeletedAt == null);
            if (order == null) return null;

            ApplyStatus(order, normalized);
            order.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetOrder(id);
        }

        public async Task<Order?> CancelAsync(long id, long userId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.DeletedAt == null);
            if (order == null) return null;

            if (order.UserId != userId)
                throw new InvalidOperationException("Unauthorized");

            if (order.Status != "pending" && order.Status != "preparing")
                throw new InvalidOperationException("This order can no longer be cancelled.");

            order.Status = "cancelled";
            order.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetOrder(id);
        }

        private void ValidateOrderRequest(OrderCreateRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                throw new InvalidOperationException("Order must contain at least one item.");

            if (string.IsNullOrWhiteSpace(request.OrderType) || !AllowedOrderTypes.Contains(request.OrderType))
                throw new InvalidOperationException("Invalid order type.");
        }

        private async Task EnsureProductsExist(OrderCreateRequest request)
        {
            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var productsFound = await _context.Products.Where(p => productIds.Contains(p.Id)).Select(p => p.Id).ToListAsync();
            var missingProducts = productIds.Except(productsFound).ToList();
            if (missingProducts.Count > 0)
                throw new InvalidOperationException($"Products not found: {string.Join(",", missingProducts)}");
        }

        private async Task EnsureAdditionalsExist(OrderCreateRequest request)
        {
            var additionalIds = request.Items.SelectMany(i => i.Additionals ?? Enumerable.Empty<AdditionalRequest>())
                .Select(a => a.IngredientId)
                .Distinct()
                .ToList();
            if (additionalIds.Count == 0) return;

            var ingredientsFound = await _context.Ingredients.Where(i => additionalIds.Contains(i.Id)).Select(i => i.Id).ToListAsync();
            var missing = additionalIds.Except(ingredientsFound).ToList();
            if (missing.Count > 0)
                throw new InvalidOperationException($"Additionals not found: {string.Join(",", missing)}");
        }

        private async Task<Order> SaveOrder(OrderCreateRequest request)
        {
            var now = DateTime.UtcNow;
            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            var additionalIds = request.Items.SelectMany(i => i.Additionals ?? Enumerable.Empty<AdditionalRequest>())
                .Select(a => a.IngredientId)
                .Distinct()
                .ToList();
            var ingredients = additionalIds.Count == 0
                ? new Dictionary<int, Ingredient>()
                : await _context.Ingredients
                    .Where(i => additionalIds.Contains(i.Id))
                    .ToDictionaryAsync(i => i.Id);

            decimal subtotal = 0;
            var order = new Order
            {
                UserId = request.UserId,
                EmployeeId = request.EmployeeId,
                DeliveryId = request.DeliveryId,
                TableId = request.TableId,
                OrderType = request.OrderType.ToLowerInvariant(),
                Status = "pending",
                Notes = request.Notes,
                PrepTimeMinutes = request.PrepTimeMinutes,
                OrderDate = now,
                CreatedAt = now,
                UpdatedAt = now
            };

            foreach (var item in request.Items)
            {
                var product = products[item.ProductId];
                var unitPrice = product.PromotionalPrice ?? product.Price;
                var itemTotal = unitPrice * item.Quantity;

                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    Notes = item.Notes,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                if (item.Additionals != null && item.Additionals.Count > 0)
                {
                    foreach (var add in item.Additionals)
                    {
                        var ingredient = ingredients[add.IngredientId];
                        var addTotal = ingredient.UnitPrice * add.Quantity;

                        orderItem.Additionals.Add(new Additional
                        {
                            IngredientId = add.IngredientId,
                            UnitPrice = ingredient.UnitPrice,
                            Quantity = add.Quantity,
                            TotalPrice = addTotal,
                            CreatedAt = now,
                            UpdatedAt = now
                        });

                        itemTotal += addTotal;
                    }
                }

            orderItem.TotalPrice = itemTotal;
            subtotal += itemTotal;
            order.OrderItems.Add(orderItem);
        }

        var discount = request.Discount ?? 0;
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var couponDiscount = await ApplyCoupon(subtotal, request.CouponCode);
            discount = Math.Max(discount, couponDiscount);
        }

        order.Discount = discount;
        order.Total = Math.Max(0, subtotal - order.Discount);
        order.Subtotal = subtotal;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return await GetOrder(order.Id) ?? order;
    }

    private async Task<decimal> ApplyCoupon(decimal subtotal, string couponCode)
    {
        var code = couponCode.Trim();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(c =>
                c.Code == code &&
                c.DeletedAt == null &&
                c.Status == true);

        if (coupon == null)
            throw new InvalidOperationException("Invalid or inactive coupon.");

        if (today < coupon.StartDate || today > coupon.EndDate)
            throw new InvalidOperationException("Coupon expired or not yet valid.");

        if (coupon.MinOrderValue > subtotal)
            throw new InvalidOperationException("Order does not meet the minimum value for this coupon.");

        if (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
            throw new InvalidOperationException("Coupon usage limit reached.");

        var discount = coupon.DiscountType.Equals("percentage", StringComparison.OrdinalIgnoreCase)
            ? Math.Round(subtotal * coupon.DiscountValue / 100, 2)
            : coupon.DiscountValue;

        coupon.UsedCount += 1;
        _context.Coupons.Update(coupon);

        return discount;
    }

        private void ApplyStatus(Order order, string normalizedStatus)
        {
            if (!AllowedStatuses.Contains(normalizedStatus))
                throw new InvalidOperationException($"Invalid status: {normalizedStatus}");

            order.Status = normalizedStatus;
            var now = DateTime.UtcNow;

            switch (normalizedStatus)
            {
                case "confirmed":
                    order.ConfirmedAt ??= now;
                    break;
                case "ready":
                    order.ReadyAt ??= now;
                    break;
                case "delivered":
                    order.DeliveredAt ??= now;
                    break;
                case "completed":
                    order.CompletedAt ??= now;
                    break;
            }
        }
    }
}
