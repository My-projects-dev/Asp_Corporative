using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Asp_Corporative.Data;
using Asp_Corporative.Models;
using Asp_Corporative.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Asp_Corporative.Areas.Front.Controllers
{
    [Area("Front")]
    public class TeamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeamController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var teams = await _context.Teams
                .Where(t => t.Status == 1)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(teams);
        }

        public async Task<IActionResult> Detail(string slug)
        {
            var team = await _context.Teams
                .Where(t => t.Slug == slug && t.Status == 1)
                .FirstOrDefaultAsync();

            if (team == null)
                return RedirectToAction(nameof(Index), new { area = "Front" });

            return View(team);
        }
    }
}
