using Microsoft.EntityFrameworkCore;
using Quick_Dish.Models;

namespace Quick_Dish.Application.Services
{
    public interface IReservationsService
    {
        Task<IEnumerable<Reservation>> GetAll();
        Task<Reservation?> GetById(long id);
        Task<IEnumerable<Reservation>> GetByUser(long userId);
        Task<IEnumerable<Table>> GetAvailableTables(int guestsCount, DateOnly reservationDate, TimeOnly startTime, TimeOnly endTime);
        Task<Reservation> CreateAsync(Reservation reservation);
        Task<Reservation?> UpdateAsync(long id, Reservation reservation);
        Task<bool> DeleteAsync(long id);
    }

    public class ReservationsService : IReservationsService
    {
        private readonly DemoDbContext _context;

        public ReservationsService(DemoDbContext context)
        {
            _context = context;
        }

        private IQueryable<Reservation> QueryWithIncludes()
        {
            return _context.Reservations
                .Where(r => r.DeletedAt == null)
                .Include(r => r.User)
                .Include(r => r.Table);
        }

        public async Task<IEnumerable<Reservation>> GetAll() => await QueryWithIncludes().ToListAsync();

        public async Task<Reservation?> GetById(long id) => await QueryWithIncludes().FirstOrDefaultAsync(r => r.Id == id);

        public async Task<IEnumerable<Reservation>> GetByUser(long userId)
        {
            return await QueryWithIncludes()
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReservationDate)
                .ThenByDescending(r => r.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Table>> GetAvailableTables(int guestsCount, DateOnly reservationDate, TimeOnly startTime, TimeOnly endTime)
        {
            var newInterval = GetInterval(reservationDate, startTime, endTime);

            var dateWindow = new[] { reservationDate.AddDays(-1), reservationDate, reservationDate.AddDays(1) };
            var reservations = await _context.Reservations
                .Where(r => r.DeletedAt == null && r.Status == true)
                .Where(r => dateWindow.Contains(r.ReservationDate))
                .Select(r => new
                {
                    r.TableId,
                    r.ReservationDate,
                    r.StartTime,
                    r.EndTime
                })
                .ToListAsync();

            var tables = await _context.Tables
                .Where(t => t.DeletedAt == null)
                .Where(t => t.Status == true)
                .Where(t => t.Capacity >= guestsCount)
                .OrderBy(t => t.Number)
                .ToListAsync();

            return tables
                .Where(t =>
                {
                    var existing = reservations.Where(r => r.TableId == t.Id);
                    return !existing.Any(r => IntervalsOverlap(newInterval, GetInterval(r.ReservationDate, r.StartTime, r.EndTime)));
                })
                .ToList();
        }

        public async Task<Reservation> CreateAsync(Reservation reservation)
        {
            await ValidateReservationAsync(reservation);
            reservation.CreatedAt = DateTime.UtcNow;
            reservation.UpdatedAt = DateTime.UtcNow;

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return await GetById(reservation.Id) ?? reservation;
        }

        public async Task<Reservation?> UpdateAsync(long id, Reservation reservation)
        {
            if (id != reservation.Id) throw new InvalidOperationException("IDs do not match.");

            var existing = await _context.Reservations.FirstOrDefaultAsync(r => r.Id == id && r.DeletedAt == null);
            if (existing == null) return null;

            await ValidateReservationAsync(reservation, id);

            _context.Entry(existing).CurrentValues.SetValues(reservation);
            existing.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetById(id) ?? existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var reservation = await _context.Reservations.FirstOrDefaultAsync(r => r.Id == id && r.DeletedAt == null);
            if (reservation == null) return false;

            reservation.DeletedAt = DateTime.UtcNow;
            reservation.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ValidateReservationAsync(Reservation reservation, long? excludeId = null)
        {
            var newInterval = GetInterval(reservation.ReservationDate, reservation.StartTime, reservation.EndTime);
            if (newInterval.End <= newInterval.Start)
                throw new InvalidOperationException("End time must be greater than start time.");

            var table = await _context.Tables.FindAsync(reservation.TableId);
            if (table == null || table.Status != true)
                throw new InvalidOperationException("Table unavailable.");

            if (table.Capacity < reservation.GuestsCount)
                throw new InvalidOperationException("Table capacity is insufficient.");

            var dateWindow = new[] { reservation.ReservationDate.AddDays(-1), reservation.ReservationDate, reservation.ReservationDate.AddDays(1) };

            var existingReservations = await _context.Reservations
                .Where(r => r.Status == true)
                .Where(r => r.DeletedAt == null)
                .Where(r => r.TableId == reservation.TableId)
                .Where(r => dateWindow.Contains(r.ReservationDate))
                .Where(r => !excludeId.HasValue || r.Id != excludeId.Value)
                .Select(r => new
                {
                    r.ReservationDate,
                    r.StartTime,
                    r.EndTime
                })
                .ToListAsync();

            var hasConflict = existingReservations.Any(r =>
                IntervalsOverlap(newInterval, GetInterval(r.ReservationDate, r.StartTime, r.EndTime)));

            if (hasConflict)
                throw new InvalidOperationException("Time conflict for this table.");
        }

        private static (DateTime Start, DateTime End) GetInterval(DateOnly date, TimeOnly start, TimeOnly end)
        {
            var startDt = date.ToDateTime(start);
            var endDt = date.ToDateTime(end);
            if (endDt <= startDt)
                endDt = endDt.AddDays(1);
            return (startDt, endDt);
        }

        private static bool IntervalsOverlap((DateTime Start, DateTime End) a, (DateTime Start, DateTime End) b)
        {
            return a.Start < b.End && b.Start < a.End;
        }
    }
}
