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
    public class AboutsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public AboutsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: Abouts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Abouts.ToListAsync());
        }

        // GET: Abouts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var about = await _context.Abouts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (about == null)
            {
                return NotFound();
            }

            return View(about);
        }

        // GET: Abouts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Abouts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Icon,IconTitle,Title,Description,Content,Status")] About about, IFormFile AboutIcon)
        {
            if (ModelState.IsValid)
            {
                if (AboutIcon != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(AboutIcon, "Uploads/AboutIcons");
                    about.Icon = uploadedFileName;
                }
                else
                {
                    ModelState.AddModelError("AboutIcon", "Şəkil seçilməyib");
                }

                about.Status = (byte)(about.Status == 1 ? 1 : 0);

                _context.Add(about);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(about);
        }

        // GET: Abouts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var about = await _context.Abouts.FindAsync(id);
            if (about == null)
            {
                return NotFound();
            }
            return View(about);
        }

        // POST: Abouts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Icon,IconTitle,Title,Description,Content,Status")] About about, IFormFile? AboutIcon)
        {
            if (id != about.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Find old information from DB
                    var existingAbout = await _context.Abouts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (existingAbout == null)
                    {
                        return NotFound();
                    }

                    // If a new image is selected
                    if (AboutIcon != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(AboutIcon, "Uploads/AboutIcons", existingAbout.Icon);

                        about.Icon = uploadedFileName;
                    }
                    else
                    {
                        about.Icon = existingAbout.Icon;
                    }

                    about.Status = (byte)(about.Status == 1 ? 1 : 0);

                    _context.Update(about);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AboutExists(about.Id))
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
            return View(about);
        }

        // GET: Abouts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var about = await _context.Abouts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (about == null)
            {
                return NotFound();
            }

            return View(about);
        }

        // POST: Abouts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var about = await _context.Abouts.FindAsync(id);

            if (!string.IsNullOrEmpty(about?.Icon))
            {
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/AboutIcons", about.Icon);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            if (about != null)
            {
                _context.Abouts.Remove(about);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AboutExists(int id)
        {
            return _context.Abouts.Any(e => e.Id == id);
        }
    }
}
