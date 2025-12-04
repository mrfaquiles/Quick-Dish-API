using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Application.Services;
using Quick_Dish.Models;
using Quick_Dish.Requests.Orders;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;

        public OrdersController(IOrdersService ordersService)
        {
            _ordersService = ordersService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders([FromQuery(Name = "category_id")] int? categoryId, [FromQuery(Name = "search")] string? search)
        {
            var orders = await _ordersService.GetOrders(categoryId, search);
            return Ok(orders);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<Order>> GetOrder(long id)
        {
            var order = await _ordersService.GetOrder(id);
            return order == null ? NotFound() : Ok(order);
        }

        [HttpGet("by-user/{userId:long}")]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrdersByUser(long userId)
        {
            var orders = await _ordersService.GetByUser(userId);
            return Ok(orders);
        }

        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(OrderCreateRequest request)
        {
            try
            {
                var order = await _ordersService.CreateAsync(request);
                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateStatus(long id, OrderStatusUpdateRequest request)
        {
            try
            {
                var order = await _ordersService.UpdateStatusAsync(id, request.Status);
                return order == null ? NotFound() : Ok(order);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:long}/cancel")]
        public async Task<ActionResult<Order>> Cancel(long id, CancelOrderRequest request)
        {
            try
            {
                var order = await _ordersService.CancelAsync(id, request.UserId);
                if (order == null) return NotFound();
                return Ok(order);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message == "Unauthorized")
                    return StatusCode(StatusCodes.Status403Forbidden, "Unauthorized");

                return UnprocessableEntity(ex.Message);
            }
        }
    }
}
