using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DemoStation.Core;
using DemoStation.Server.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoStation.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DailyWorkshopsController : ControllerBase
    {
        private readonly DBContext _context;

        public DailyWorkshopsController(DBContext context)
        {
            _context = context;
        }

        // GET: api/DailyWorkshops
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DailyWorkshop>>> GetDailyWorkshops()
        {
            return await _context.DailyWorkshops
                .OrderByDescending(x => x.WorkDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
        }

        // GET: api/DailyWorkshops/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DailyWorkshop>> GetDailyWorkshop(int id)
        {
            var dailyWorkshop = await _context.DailyWorkshops.FindAsync(id);

            if (dailyWorkshop == null)
                return NotFound();

            return dailyWorkshop;
        }

        // GET: api/DailyWorkshops/ByDate?date=2026-04-27
        [HttpGet("ByDate")]
        public async Task<ActionResult<IEnumerable<DailyWorkshop>>> GetDailyWorkshopsByDate([FromQuery] DateTime? date)
        {
            var targetDate = (date ?? DateTime.Today).Date;

            var dailyWorkshops = await _context.DailyWorkshops
                .Where(x => x.WorkDate.Date == targetDate)
                .OrderBy(x => x.Id)
                .ToListAsync();

            return dailyWorkshops;
        }

        // PUT: api/DailyWorkshops/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDailyWorkshop(int id, DailyWorkshop dailyWorkshop)
        {
            if (id != dailyWorkshop.Id)
                return BadRequest();

            if (!await _context.Workshops.AnyAsync(w => w.Id == dailyWorkshop.WorkshopId))
                return BadRequest("WorkshopId does not exist.");

            dailyWorkshop.WorkDate = dailyWorkshop.WorkDate.Date;
            dailyWorkshop.Workshop = null;

            if (dailyWorkshop.MorningMealGiven)
            {
                if (dailyWorkshop.MorningMealCouter <= 0)
                    return BadRequest("Morning meals count is required.");

                if (dailyWorkshop.MorningMealTime == null)
                    dailyWorkshop.MorningMealTime = DateTime.Now;

                if (string.IsNullOrWhiteSpace(dailyWorkshop.MorningBarcode))
                    dailyWorkshop.MorningBarcode = GenerateMealBarcode(prefix: "MLM", dailyWorkshop.WorkDate, dailyWorkshop.Id);
            }
            else
            {
                // Allow cancellation / correction
                if (dailyWorkshop.MorningMealCouter < 0)
                    return BadRequest("Morning meals count is invalid.");
            }

            if (dailyWorkshop.EveningMealGiven)
            {
                if (!dailyWorkshop.EveningExpected)
                    return BadRequest("Evening meal is not allowed for this workshop.");

                if (dailyWorkshop.EveningMealCounter <= 0)
                    return BadRequest("Evening meals count is required.");

                if (dailyWorkshop.EveningMealTime == null)
                    dailyWorkshop.EveningMealTime = DateTime.Now;

                if (string.IsNullOrWhiteSpace(dailyWorkshop.EveningBarcode))
                    dailyWorkshop.EveningBarcode = GenerateMealBarcode(prefix: "MLE", dailyWorkshop.WorkDate, dailyWorkshop.Id);
            }
            else
            {
                if (dailyWorkshop.EveningMealCounter < 0)
                    return BadRequest("Evening meals count is invalid.");
            }

            _context.Entry(dailyWorkshop).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(dailyWorkshop);
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                return Conflict("Duplicate DailyWorkshop for same WorkshopId and WorkDate.");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DailyWorkshopExists(id))
                    return NotFound();

                throw;
            }
        }

        // POST: api/DailyWorkshops
        [HttpPost]
        public async Task<ActionResult<DailyWorkshop>> PostDailyWorkshop(DailyWorkshop dailyWorkshop)
        {
            if (!await _context.Workshops.AnyAsync(w => w.Id == dailyWorkshop.WorkshopId))
                return BadRequest("WorkshopId does not exist.");

            // Create-only: issuance should happen via update so we can generate barcodes based on the saved Id.
            if (dailyWorkshop.MorningMealGiven || dailyWorkshop.EveningMealGiven)
                return BadRequest("Create DailyWorkshop first, then issue meals via update.");

            dailyWorkshop.WorkDate = dailyWorkshop.WorkDate.Date;
            dailyWorkshop.CreatedAt = DateTime.Now;
            dailyWorkshop.Workshop = null;

            _context.DailyWorkshops.Add(dailyWorkshop);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                return Conflict("Duplicate DailyWorkshop for same WorkshopId and WorkDate.");
            }

            return CreatedAtAction(nameof(GetDailyWorkshop), new { id = dailyWorkshop.Id }, dailyWorkshop);
        }

        // DELETE: api/DailyWorkshops/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDailyWorkshop(int id)
        {
            var dailyWorkshop = await _context.DailyWorkshops.FindAsync(id);
            if (dailyWorkshop == null)
                return NotFound();

            _context.DailyWorkshops.Remove(dailyWorkshop);
            await _context.SaveChangesAsync();

            return Ok(dailyWorkshop);
        }

        private bool DailyWorkshopExists(int id)
        {
            return _context.DailyWorkshops.Any(e => e.Id == id);
        }

        private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        {
            // SQL Server unique constraint violations are typically 2601 or 2627.
            // We keep it string-based to avoid provider-specific references.
            var message = ex.InnerException?.Message ?? ex.Message;
            return message.Contains("2601") || message.Contains("2627");
        }

        private static string GenerateMealBarcode(string prefix, DateTime workDate, int dailyWorkshopId)
        {
            return $"{prefix}-{workDate.Year}-{dailyWorkshopId:D6}";
        }
    }
}
