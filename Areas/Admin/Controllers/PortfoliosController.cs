using Asp_Corporative.Data;
using Asp_Corporative.Models;
using Asp_Corporative.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using System.Text.Json;

namespace Asp_Corporative.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class PortfoliosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public PortfoliosController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: Portfolios
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Portfolios.Include(p => p.Category);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Portfolios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var portfolio = await _context.Portfolios
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (portfolio == null)
            {
                return NotFound();
            }

            return View(portfolio);
        }

        // GET: Portfolios/Create
        public IActionResult Create()
        {
            ViewData["CatId"] = new SelectList(_context.Categories
                .Where(c => c.Status == 1)
                .ToList(), 
                "Id", "Name");

            return View();
        }

        // POST: Portfolios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CatId,Image,Title,Subtitle,Description,Status")] Portfolio portfolio, IFormFile PortfolioImage)
        {
            
            if (ModelState.IsValid)
            {
                if (PortfolioImage != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(PortfolioImage, "Uploads/PortfolioImages");
                    portfolio.Image = uploadedFileName;
                    System.Diagnostics.Debug.Write("PortfolioImage != null");
                }
                else
                {
                    ModelState.AddModelError("PortfolioImage", "Şəkil seçilməyib");
                    System.Diagnostics.Debug.Write("PortfolioImage == null");
                    
                }

                portfolio.Status = (byte)(portfolio.Status == 1 ? 1 : 0);

                _context.Add(portfolio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CatId"] = new SelectList(_context.Categories, "Id", "Name", portfolio.CatId);
            return View(portfolio);
        }

        // GET: Portfolios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var portfolio = await _context.Portfolios.FindAsync(id);
            if (portfolio == null)
            {
                return NotFound();
            }
            ViewData["CatId"] = new SelectList(_context.Categories
                .Where(c => c.Status == 1)
                .ToList(), 
                "Id", "Name", 
                portfolio.CatId);

            return View(portfolio);
        }

        // POST: Portfolios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CatId,Image,Title,Subtitle,Description,Status,CreatedAt,UpdatedAt,DeletedAt")] Portfolio portfolio, IFormFile? PortfolioImage)
        {
            if (id != portfolio.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingPortfolio = await _context.Portfolios.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (existingPortfolio == null)
                    {
                        return NotFound();
                    }

                    if (PortfolioImage != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(PortfolioImage, "Uploads/PortfolioImages", existingPortfolio.Image);

                        portfolio.Image = uploadedFileName;
                    }
                    else
                    {
                        portfolio.Image = existingPortfolio.Image;
                    }

                    portfolio.Status = (byte)(portfolio.Status == 1 ? 1 : 0);

                    _context.Update(portfolio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PortfolioExists(portfolio.Id))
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
            ViewData["CatId"] = new SelectList(_context.Categories, "Id", "Title", portfolio.CatId);
            return View(portfolio);
        }

        // GET: Portfolios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var portfolio = await _context.Portfolios
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (portfolio == null)
            {
                return NotFound();
            }

            return View(portfolio);
        }

        // POST: Portfolios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var portfolio = await _context.Portfolios.FindAsync(id);
            if (portfolio != null)
            {
                if (!string.IsNullOrEmpty(portfolio.Image))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/PortfolioImages", portfolio.Image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Portfolios.Remove(portfolio);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PortfolioExists(int id)
        {
            return _context.Portfolios.Any(e => e.Id == id);
        }
    }
}
