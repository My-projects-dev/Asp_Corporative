using Asp_Corporative.Data;
using Asp_Corporative.Models;
using Asp_Corporative.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace Asp_Corporative.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class IntentionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public IntentionsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;

        }

        // GET: Intentions
        public async Task<IActionResult> Index()
        {
            return View(await _context.Intentions.ToListAsync());
        }

        // GET: Intentions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var intention = await _context.Intentions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (intention == null)
            {
                return NotFound();
            }

            return View(intention);
        }

        // GET: Intentions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Intentions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Image,Title,Content,Status,CreatedAt,UpdatedAt,DeletedAt")] Intention intention, IFormFile IntentionImage)
        {
            if (ModelState.IsValid)
            {
                if (IntentionImage != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(IntentionImage, "Uploads/IntentionImages");
                    intention.Image = uploadedFileName;
                }
                else
                {
                    ModelState.AddModelError("IntentionImage", "Şəkil seçilməyib");
                }

                intention.Status = (byte)(intention.Status == 1 ? 1 : 0);

                _context.Add(intention);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(intention);
        }

        // GET: Intentions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var intention = await _context.Intentions.FindAsync(id);
            if (intention == null)
            {
                return NotFound();
            }
            return View(intention);
        }

        // POST: Intentions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Image,Title,Content,Status,CreatedAt,UpdatedAt,DeletedAt")] Intention intention, IFormFile? IntentionImage)
        {
            if (id != intention.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Find old information from DB
                    var existingIntention = await _context.Intentions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (existingIntention == null)
                    {
                        return NotFound();
                    }

                    // If a new image is selected
                    if (IntentionImage != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(IntentionImage, "Uploads/IntentionImages", existingIntention.Image);

                        intention.Image = uploadedFileName;
                    }
                    else
                    {
                        intention.Image = existingIntention.Image;
                    }

                    intention.Status = (byte)(intention.Status == 1 ? 1 : 0);

                    _context.Update(intention);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IntentionExists(intention.Id))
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
            return View(intention);
        }

        // GET: Intentions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var intention = await _context.Intentions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (intention == null)
            {
                return NotFound();
            }

            return View(intention);
        }

        // POST: Intentions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var intention = await _context.Intentions.FindAsync(id);
            if (intention != null)
            {
                if (!string.IsNullOrEmpty(intention.Image))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/IntentionImages", intention.Image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Intentions.Remove(intention);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IntentionExists(int id)
        {
            return _context.Intentions.Any(e => e.Id == id);
        }
    }
}
