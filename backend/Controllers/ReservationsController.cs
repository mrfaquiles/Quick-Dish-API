using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Application.Services;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/reservations")]
    public class ReservationsController : BaseApiController<Reservation, long>
    {
        private readonly IReservationsService _reservationsService;

        public ReservationsController(IGenericRepository<Reservation, long> repository, IReservationsService reservationsService)
            : base(repository)
        {
            _reservationsService = reservationsService;
        }

        protected override bool UseSoftDelete => true;
        protected override string[] IncludeRelations => new[] { "User", "Table" };

        [HttpGet]
        public override async Task<ActionResult<IEnumerable<Reservation>>> GetItems()
        {
            var items = await _reservationsService.GetAll();
            return Ok(items);
        }

        [HttpGet("{id:long}")]
        public override async Task<ActionResult<Reservation>> GetItem(long id)
        {
            var reservation = await _reservationsService.GetById(id);
            return reservation == null ? NotFound() : Ok(reservation);
        }

        [HttpGet("/api/available-tables")]
        public async Task<ActionResult<IEnumerable<Table>>> GetAvailableTables(
            [FromQuery(Name = "guests_count")] int guestsCount,
            [FromQuery(Name = "reservation_date")] DateOnly reservationDate,
            [FromQuery(Name = "start_time")] TimeOnly startTime,
            [FromQuery(Name = "end_time")] TimeOnly endTime)
        {
            var available = await _reservationsService.GetAvailableTables(guestsCount, reservationDate, startTime, endTime);
            return Ok(available);
        }

        [HttpGet("by-user/{userId:long}")]
        public async Task<ActionResult<IEnumerable<Reservation>>> GetByUser(long userId)
        {
            var reservations = await _reservationsService.GetByUser(userId);
            return Ok(reservations);
        }
    }
}
