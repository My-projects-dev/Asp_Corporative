using Microsoft.AspNetCore.Mvc;
using Asp_Corporative.Data;

namespace Asp_Corporative.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public FooterViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var services = _context.Services.Where(t => t.Status == 1).ToList();
            return View(services);
        }
    }
}
