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
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public ServicesController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: Services
        public async Task<IActionResult> Index()
        {
            return View(await _context.Services.ToListAsync());
        }

        // GET: Services/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services
                .FirstOrDefaultAsync(m => m.Id == id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // GET: Services/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Services/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Slug,Image,Logo,Title,Description,Content,PdfFile,Status,CreatedAt,UpdatedAt,DeletedAt")] Service service, IFormFile? ServiceImage, IFormFile? ServiceLogo, IFormFile? ServicePdfFile)
        {
            if (ModelState.IsValid)
            {
                if (ServiceImage != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(ServiceImage, "Uploads/ServiceImages");
                    service.Image = uploadedFileName;
                }

                if (ServiceLogo != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(ServiceLogo, "Uploads/ServiceLogos");
                    service.Logo = uploadedFileName;
                }

                if (ServicePdfFile != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(ServicePdfFile, "Uploads/ServicePdfs");
                    service.PdfFile = uploadedFileName;
                }

                service.Status = (byte)(service.Status == 1 ? 1 : 0);

                _context.Add(service);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        // GET: Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }
            return View(service);
        }

        // POST: Services/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Slug,Image,Logo,Title,Description,Content,PdfFile,Status,CreatedAt,UpdatedAt,DeletedAt")] Service service, IFormFile? ServiceImage, IFormFile? ServiceLogo, IFormFile? ServicePdfFile)
        {
            if (id != service.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Find old information from DB
                    var existingService = await _context.Services.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (existingService == null)
                    {
                        return NotFound();
                    }

                    // If a new image is selected
                    if (ServiceImage != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(ServiceImage, "Uploads/ServiceImages", existingService.Image);

                        service.Image = uploadedFileName;
                    }
                    else
                    {
                        service.Image = existingService.Image;
                    }

                    // If a new logo is selected
                    if (ServiceLogo != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(ServiceLogo, "Uploads/ServiceLogos", existingService.Logo);

                        service.Logo = uploadedFileName;
                    }
                    else
                    {
                        service.Logo = existingService.Logo;
                    }

                    if (ServicePdfFile != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(ServicePdfFile, "Uploads/ServicePdfs", existingService.PdfFile);

                        service.PdfFile = uploadedFileName;
                    }
                    else
                    {
                        service.PdfFile = existingService.PdfFile;
                    }

                    service.Status = (byte)(service.Status == 1 ? 1 : 0);

                    _context.Update(service);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceExists(service.Id))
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
            return View(service);
        }

        // GET: Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services
                .FirstOrDefaultAsync(m => m.Id == id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // POST: Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                if (!string.IsNullOrEmpty(service.Image))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/ServiceImages", service.Image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                if (!string.IsNullOrEmpty(service.Logo))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/ServiceLogos", service.Logo);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                if (!string.IsNullOrEmpty(service.PdfFile))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/ServicePdfs", service.PdfFile);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Services.Remove(service);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ServiceExists(int id)
        {
            return _context.Services.Any(e => e.Id == id);
        }
    }
}
