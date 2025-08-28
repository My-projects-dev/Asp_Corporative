using Asp_Corporative.Data;
using Asp_Corporative.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Asp_Corporative.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ChartsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChartsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Charts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Charts.ToListAsync());
        }

        // GET: Charts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chart = await _context.Charts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chart == null)
            {
                return NotFound();
            }

            return View(chart);
        }

        // GET: Charts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Charts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Content,Location,Consultant,Project,Status")] Chart chart)
        {
            if (ModelState.IsValid)
            {
                chart.Status = (byte)(chart.Status == 1 ? 1 : 0);

                _context.Add(chart);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(chart);
        }

        // GET: Charts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chart = await _context.Charts.FindAsync(id);
            if (chart == null)
            {
                return NotFound();
            }
            return View(chart);
        }

        // POST: Charts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,Location,Consultant,Project,Status")] Chart chart)
        {
            if (id != chart.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    chart.Status = (byte)(chart.Status == 1 ? 1 : 0);
                    _context.Update(chart);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChartExists(chart.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(chart);
        }

        // GET: Charts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chart = await _context.Charts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (chart == null)
            {
                return NotFound();
            }

            return View(chart);
        }

        // POST: Charts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chart = await _context.Charts.FindAsync(id);
            if (chart != null)
            {
                _context.Charts.Remove(chart);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChartExists(int id)
        {
            return _context.Charts.Any(e => e.Id == id);
        }
    }
}
