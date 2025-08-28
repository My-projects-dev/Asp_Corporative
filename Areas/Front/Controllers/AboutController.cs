using Asp_Corporative.Data;
using Asp_Corporative.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Asp_Corporative.Areas.Front.Controllers
{
    [Area("Front")]
    public class AboutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var abouts = await _context.Abouts
                .Where(a => a.Status == 1)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            var services = await _context.Services
                .Where(s => s.Status == 1)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            var teams = await _context.Teams
                .Where(t => t.Status == 1)
                .OrderByDescending(t => t.CreatedAt)
                .Take(3)
                .ToListAsync();

            return View( new AboutViewModel
            {
                Abouts = abouts,
                Teams = teams,
                Services = services,
            });
        }

        // GET: /About/Detail/{id}
        public async Task<IActionResult> Detail(int id)
        {
            var about = await _context.Abouts
                .Where(t => t.Id == id && t.Status == 1)
                .FirstOrDefaultAsync();

            if (about == null)
                return RedirectToAction(nameof(Index), new { area = "Front" }); ;

            return View(about);
        }
    }
}
