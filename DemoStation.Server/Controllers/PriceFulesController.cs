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
    public class PriceFulesController : ControllerBase
    {
        private readonly DBContext _context;

        public PriceFulesController(DBContext context)
        {
            _context = context;
        }

        // GET: api/PriceFules
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PriceFule>>> GetpriceFules()
        {
            return await _context.priceFules.ToListAsync();
        }

        // GET: api/PriceFules/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PriceFule>> GetPriceFuleById(int id)
        {
            var priceFule = await _context.priceFules.FindAsync(id);

            if (priceFule == null)
            {
                return NotFound();
            }

            return priceFule;
        }

        // PUT: api/PriceFules/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPriceFule(int id, PriceFule priceFule)
        {
            if (id != priceFule.Id)
            {
                return BadRequest();
            }

            _context.Entry(priceFule).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(priceFule);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PriceFuleExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            
        }

        // POST: api/PriceFules
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PriceFule>> PostPriceFule(PriceFule priceFule)
        {
            _context.priceFules.Add(priceFule);
            await _context.SaveChangesAsync();

            return Ok(priceFule);
        }

        // DELETE: api/PriceFules/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePriceFule(int id)
        {
            var priceFule = await _context.priceFules.FindAsync(id);
            if (priceFule == null)
            {
                return NotFound();
            }

            _context.priceFules.Remove(priceFule);
            await _context.SaveChangesAsync();

            return Ok(priceFule);
        }

        private bool PriceFuleExists(int id)
        {
            return _context.priceFules.Any(e => e.Id == id);
        }
    }
}
