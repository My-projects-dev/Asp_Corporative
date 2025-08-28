using Asp_Corporative.Data;
using Asp_Corporative.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Asp_Corporative.Areas.Front.Controllers
{
    [Area("Front")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var categories = _context.Categories
                .Where(x => x.Status == 1)
                .ToList();

            var offer = _context.Offers
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefault();

            var chart = _context.Charts
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefault();

            var sliders = _context.Sliders
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            var goals = _context.Intentions
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            var services = _context.Services
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            var blogs = _context.Blogs
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .Take(2)
                .ToList();

            var teams = _context.Teams
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .Take(3)
                .ToList();

            var abouts = _context.Abouts
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .Take(3)
                .ToList();

            var portfolios = _context.Portfolios
                .Where(x => x.Status == 1)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            var model = new HomeViewModel
            {
                Categories = categories,
                Offer = offer,
                Chart = chart,
                Sliders = sliders,
                Goals = goals,
                Services = services,
                Blogs = blogs,
                Teams = teams,
                Abouts = abouts,
                Portfolios = portfolios
            };

            return View(model);
        }

    }
}
