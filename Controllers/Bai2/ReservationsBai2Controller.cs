using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab6.Data.Bai2;
using Lab6.Models.Bai2;

namespace Lab6.Controllers.Bai2
{
    [Route("api/bai2/[controller]")]
    [ApiController]
    public class ReservationsBai2Controller : ControllerBase
    {
        private readonly ReservationContextBai2 _context;

        public ReservationsBai2Controller(ReservationContextBai2 context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservationBai2>>> GetReservationsBai2()
        {
            if (_context.ReservationsBai2 == null)
            {
                return NotFound();
            }
            return await _context.ReservationsBai2.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ReservationBai2>> GetReservationBai2(int id)
        {
            if (_context.ReservationsBai2 == null)
            {
                return NotFound();
            }
            var reservation = await _context.ReservationsBai2.FindAsync(id);

            if (reservation == null)
            {
                return NotFound();
            }

            return reservation;
        }

        [HttpPost]
        public async Task<ActionResult<ReservationBai2>> PostReservationBai2(ReservationBai2 reservation)
        {
            if (_context.ReservationsBai2 == null)
            {
                return Problem("Entity set 'ReservationContextBai2.ReservationsBai2' is null.");
            }
            
            reservation.Id = 0;
            
            _context.ReservationsBai2.Add(reservation);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetReservationBai2", new { id = reservation.Id }, reservation);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutReservationBai2(int id, ReservationBai2 reservation)
        {
            if (id != reservation.Id)
            {
                return BadRequest();
            }

            _context.Entry(reservation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservationBai2Exists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReservationBai2(int id)
        {
            if (_context.ReservationsBai2 == null)
            {
                return NotFound();
            }
            var reservation = await _context.ReservationsBai2.FindAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }

            _context.ReservationsBai2.Remove(reservation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReservationBai2Exists(int id)
        {
            return (_context.ReservationsBai2?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
