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
    public class ManifestsController : ControllerBase
    {
        private readonly DBContext _context;

        public ManifestsController(DBContext context)
        {
            _context = context;
        }

        // GET: api/Manifests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Manifest>>> GetManifests()
        {
            return await _context.Manifests.OrderByDescending(x=>x.Id).ToListAsync();
        }

        // GET: api/Manifests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Manifest>> GetManifest(int id)
        {
            var manifest = await _context.Manifests.FindAsync(id);

            if (manifest == null)
            {
                return NotFound();
            }

            return manifest;
        }

        [HttpGet("Last")]
        public async Task<ActionResult<Manifest?>> GetLastManifest() // Renamed from GetLastInvoice
        {
            var lastManifest = await _context.Manifests.OrderByDescending(i => i.Id).FirstOrDefaultAsync();
            if (lastManifest == null)
            {
                return Ok(null);
            }
            return lastManifest;
        }

        // PUT: api/Manifests/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutManifest(int id, Manifest manifest)
        {
            if (id != manifest.Id)
            {
                return BadRequest();
            }

            // Fetch the existing manifest from the database
            var existingManifest = await _context.Manifests.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);

            if (existingManifest == null)
            {
                return NotFound();
            }

            // Ensure that the foreign key IDs exist before updating
            if (!await _context.Workshops.AnyAsync(w => w.Id == manifest.WorkshopId))
            {
                return BadRequest("WorkshopId does not exist.");
            }
            if (!await _context.Representatives.AnyAsync(r => r.Id == manifest.RepresentativeId))
            {
                return BadRequest("RepresentativeId does not exist.");
            }
            if (!await _context.Items.AnyAsync(i => i.Id == manifest.ItemId))
            {
                return BadRequest("ItemId does not exist.");
            }

            // Detach the existing entity if it's already tracked (important for AsNoTracking approach)
            // This line might not be strictly necessary if AsNoTracking is used, but good for robustness.
            var trackedEntity = _context.ChangeTracker.Entries<Manifest>().FirstOrDefault(e => e.Entity.Id == id);
            if (trackedEntity != null)
            {
                _context.Entry(trackedEntity.Entity).State = EntityState.Detached;
            }

            // Attach the incoming manifest and mark it as modified
            _context.Entry(manifest).State = EntityState.Modified;

            // Set navigation properties to null to prevent EF from trying to update them
            // This is crucial to avoid foreign key constraint issues if the incoming manifest
            // has null or incomplete navigation objects.
            manifest.Workshop = null;
            manifest.Representative = null;
            manifest.Item = null;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ManifestExists(id))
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

        // POST: api/Manifests
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Manifest>> PostManifest(Manifest manifest)
        {
            // 1. Validation أساسي
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 2. تحقق Foreign Keys
            if (!await _context.Workshops.AnyAsync(w => w.Id == manifest.WorkshopId))
                return BadRequest("ورشة غير موجودة.");

            if (!await _context.Representatives.AnyAsync(r => r.Id == manifest.RepresentativeId))
                return BadRequest("مندوب غير موجود.");

            if (!await _context.Items.AnyAsync(i => i.Id == manifest.ItemId))
                return BadRequest("بضاعة غير موجودة.");

            // 3. تحقق QRalbayan فريد + غير فارغ
            if (string.IsNullOrWhiteSpace(manifest.QRalbayan))
                return BadRequest("QR البيان مطلوب وغير فارغ.");

            if (await _context.Manifests.AnyAsync(m => m.QRalbayan == manifest.QRalbayan))
                return Conflict("QR البيان مكرر! يجب أن يكون فريداً.");

            // 4. Set auto properties
            manifest.Ceratedate = DateTime.Now;
            if (string.IsNullOrEmpty(manifest.QrCode))
                manifest.QrCode = GenerateQrCode(manifest); // دالة توليد QR

            // 5. Clear navigation لتجنب duplicate insert
            manifest.Workshop = null;
            manifest.Representative = null;
            manifest.Item = null;

            // 6. Add + Save
            _context.Manifests.Add(manifest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetManifest), new { id = manifest.Id }, manifest);
        }

        private string GenerateQrCode(Manifest manifest)
        {
            var last = _context.Manifests.OrderByDescending(m => m.Id).FirstOrDefault();
            int nextNum = last?.Id + 1 ?? 1;
            return $"MN-{DateTime.Now.Year}-{nextNum:D6}";
        }

        // DELETE: api/Manifests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteManifest(int id)
        {
            var manifest = await _context.Manifests.FindAsync(id);
            if (manifest == null)
            {
                return NotFound();
            }

            _context.Manifests.Remove(manifest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("Search/{query}")] // Corrected route for search
        public async Task<ActionResult<List<Manifest>>> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Search keyword cannot be empty.");
            }
            var manifests = await _context.Manifests.Where(x => x.Id.ToString() == query ||
                                                    x.NumberEsail.ToString() == query ||
                                                    x.CarNumber.Contains(query) ||
                                                    x.QrCode == query ||
                                                    x.StatementNumber.Contains(query)).ToListAsync();
            return manifests;

        }

        // GET: api/Manifests/ByDate
        [HttpGet("ByDate")]
        public async Task<ActionResult<IEnumerable<Manifest>>> GetManifestsByDate([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = _context.Manifests.AsQueryable();

            // إذا لم يتم تحديد تواريخ، نعرض بيانات اليوم فقط
            if (!startDate.HasValue && !endDate.HasValue)
            {
                var today = DateTime.Today;
                query = query.Where(m => m.Ceratedate.Date == today);
            }
            else
            {
                if (startDate.HasValue)
                    query = query.Where(m => m.Ceratedate.Date >= startDate.Value.Date);

                if (endDate.HasValue)
                    query = query.Where(m => m.Ceratedate.Date <= endDate.Value.Date);
            }

            return await query.OrderByDescending(x => x.Id).ToListAsync();
        }

        // GET: api/Manifests/WorkedWorkshops?date=2026-04-27
        // ترجع الورشات التي لديها حركة (Manifest) في نفس اليوم
        [HttpGet("WorkedWorkshops")]
        public async Task<ActionResult<List<Workshop>>> GetWorkedWorkshops([FromQuery] DateTime? date)
        {
            var targetDate = (date ?? DateTime.Today).Date;

            var workshopIds = await _context.Manifests
                .Where(m => m.Ceratedate.Date == targetDate)
                .Select(m => m.WorkshopId)
                .Distinct()
                .ToListAsync();

            var workshops = await _context.Workshops
                .Where(w => workshopIds.Contains(w.Id))
                .ToListAsync();

            return workshops;
        }
        [HttpGet("Export")]
        public async Task<IActionResult> ExportToExcel([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = _context.Manifests.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(m => m.Ceratedate.Date >= startDate.Value.Date);
            if (endDate.HasValue)
                query = query.Where(m => m.Ceratedate.Date <= endDate.Value.Date);

            var manifests = await query.ToListAsync();

            // بناء CSV...
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Id,QrCode,StatementNumber,CarNumber,Price,Date");
            foreach (var m in manifests)
            {
                csv.AppendLine($"{m.Id},{m.QrCode},{m.StatementNumber},{m.CarNumber},{m.Price},{m.Ceratedate:yyyy-MM-dd}");
            }

            return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Manifests_{DateTime.Now:yyyyMMdd}.xlsx");
        }
        private bool ManifestExists(int id)
        {
            return _context.Manifests.Any(e => e.Id == id);
        }
    }
}
