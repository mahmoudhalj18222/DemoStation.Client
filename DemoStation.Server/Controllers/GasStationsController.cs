using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DemoStation.Core;
using DemoStation.Server.Data;

namespace DemoStation.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GasStationsController : ControllerBase
    {
        private readonly DBContext _context;

        public GasStationsController(DBContext context)
        {
            _context = context;
        }

        // GET: api/GasStations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GasStations>>> GetGasStations()
        {
            return await _context.GasStations.ToListAsync();
        }

        // GET: api/GasStations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GasStations>> GetGasStations(int id)
        {
            var gasStations = await _context.GasStations.FindAsync(id);

            if (gasStations == null)
            {
                return NotFound();
            }

            return gasStations;
        }

        // PUT: api/GasStations/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGasStations(int id, GasStations gasStations)
        {
            if (id != gasStations.Id)
            {
                return BadRequest();
            }

            _context.Entry(gasStations).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(gasStations);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GasStationsExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

           
        }

        // POST: api/GasStations
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<GasStations>> PostGasStations(GasStations gasStations)
        {
            _context.GasStations.Add(gasStations);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetGasStations", new { id = gasStations.Id }, gasStations);
        }

        // DELETE: api/GasStations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGasStations(int id)
        {
            var gasStations = await _context.GasStations.FindAsync(id);
            if (gasStations == null)
            {
                return NotFound();
            }

            _context.GasStations.Remove(gasStations);
            await _context.SaveChangesAsync();

            return Ok(gasStations);
        }

        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<GasStations>>> SearchGasStation([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search keyword cannot be empty.");
            }

            var gasStation = await _context.GasStations
                .Where(x =>
                    x.Id.ToString() == query ||
                    (x.Name ?? string.Empty).Contains(query) ||
                    (x.Address ?? string.Empty).Contains(query))
                .ToListAsync();

            if (!gasStation.Any())
            {
                return NotFound("No gasStation found matching the search criteria.");
            }

            return gasStation;
        }

        private bool GasStationsExists(int id)
        {
            return _context.GasStations.Any(e => e.Id == id);
        }
    }
}
