using Asp_Corporative.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Asp_Corporative.ViewModel;

namespace Asp_Corporative.Areas.Front.Controllers
{
    [Area("Front")]
    public class PortfolioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PortfolioController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Where(c => c.Status == 1)
                .ToListAsync();

            var portfolios = await _context.Portfolios
                .Where(p => p.Status == 1)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var viewModel = new PortfolioViewModel
            {
                Categories = categories,
                Portfolios = portfolios
            };

            return View(viewModel);
        }

        // GET: /Portfolio/Detail/{id}
        public async Task<IActionResult> Detail(int id)
        {
            var about = await _context.Portfolios
                .Where(t => t.Id == id && t.Status == 1)
                .FirstOrDefaultAsync();

            if (about == null)
                return RedirectToAction(nameof(Index), new { area = "Front" }); ;

            return View(about);
        }
    }
}