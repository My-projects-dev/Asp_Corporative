using Asp_Corporative.Data;
using Microsoft.AspNetCore.Mvc;
using Asp_Corporative.ViewModel;
using System.Runtime.Intrinsics.X86;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Asp_Corporative.Areas.Front.Controllers
{
    [Area("Front")]
    public class BlogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BlogController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Blog
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;

            var blogs = await _context.Blogs
                .Where(b => b.Status == 1)
                .OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var totalBlogs = await _context.Blogs
                .Where(b => b.Status == 1)
                .CountAsync();

            var viewModel = new BlogListViewModel
            {
                Blogs = blogs,
                CurrentPage = page,
                TotalPages = (int)System.Math.Ceiling(totalBlogs / (double)pageSize)
            };

            return View(viewModel);
        }

        // GET: /Blog/Detail/{slug}
        public async Task<IActionResult> Detail(string slug)
        {

            var blog = await _context.Blogs
                .Where(b => b.Slug == slug && b.Status == 1)
                .FirstOrDefaultAsync();

            if (blog == null)
                return RedirectToAction(nameof(Index), new { area = "Front" });

            return View(blog);
        }
    }
}
