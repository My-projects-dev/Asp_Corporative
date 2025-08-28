using Asp_Corporative.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Asp_Corporative.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Asp_Corporative.Areas.Front.Controllers
{
    [Area("Front")]
    public class ServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiceController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var faqs = await _context.Faqs
                .Where(f => f.Status == 1)
                .ToListAsync();

            var services = await _context.Services
                .Where(s => s.Status == 1)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            var reviews = await _context.CustomerReviews
                .Where(r => r.Status == 1)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var viewModel = new ServiceViewModel
            {
                Faqs = faqs,
                Reviews = reviews,
                Services = services,
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Detail(string slug)
        {

            var services = await _context.Services
                .Where(s => s.Status == 1)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            var service = await _context.Services
                .Where(s => s.Slug == slug && s.Status == 1)
                .FirstOrDefaultAsync();

            if (service == null)
                return RedirectToAction(nameof(Index), new { area = "Front" });

            var viewModel = new ServiceDetailViewModel
            {
                Service = service,
                Services = services,
            };

            return View(viewModel);
        }
    }
}