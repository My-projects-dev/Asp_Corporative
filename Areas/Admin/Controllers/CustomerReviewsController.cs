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
    public class CustomerReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public CustomerReviewsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: CustomerReviews
        public async Task<IActionResult> Index()
        {
            return View(await _context.CustomerReviews.ToListAsync());
        }

        // GET: CustomerReviews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerReview = await _context.CustomerReviews
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customerReview == null)
            {
                return NotFound();
            }

            return View(customerReview);
        }

        // GET: CustomerReviews/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CustomerReviews/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Image,Profession,Fullname,Content,Status,CreatedAt,UpdatedAt,DeletedAt")] CustomerReview customerReview, IFormFile CustomerImage)
        {
            if (ModelState.IsValid)
            {
                if (CustomerImage != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(CustomerImage, "Uploads/CustomerImages");
                    customerReview.Image = uploadedFileName;
                }
                else
                {
                    ModelState.AddModelError("CustomerImage", "Şəkil seçilməyib");
                }

                customerReview.Status = (byte)(customerReview.Status == 1 ? 1 : 0);

                _context.Add(customerReview);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customerReview);
        }

        // GET: CustomerReviews/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerReview = await _context.CustomerReviews.FindAsync(id);
            if (customerReview == null)
            {
                return NotFound();
            }
            return View(customerReview);
        }

        // POST: CustomerReviews/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Image,Profession,Fullname,Content,Status,CreatedAt,UpdatedAt,DeletedAt")] CustomerReview customerReview, IFormFile? CustomerImage)
        {
            if (id != customerReview.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Find old information from DB
                    var existingCustomer = await _context.CustomerReviews.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (existingCustomer == null)
                    {
                        return NotFound();
                    }

                    // If a new image is selected
                    if (CustomerImage != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(CustomerImage, "Uploads/CustomerImages", existingCustomer.Image);

                        customerReview.Image = uploadedFileName;
                    }
                    else
                    {
                        customerReview.Image = existingCustomer.Image;
                    }

                    customerReview.Status = (byte)(customerReview.Status == 1 ? 1 : 0);

                    _context.Update(customerReview);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerReviewExists(customerReview.Id))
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
            return View(customerReview);
        }

        // GET: CustomerReviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerReview = await _context.CustomerReviews
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customerReview == null)
            {
                return NotFound();
            }

            return View(customerReview);
        }

        // POST: CustomerReviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customerReview = await _context.CustomerReviews.FindAsync(id);
            if (customerReview != null)
            {
                if (!string.IsNullOrEmpty(customerReview.Image))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/CustomerImages", customerReview.Image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.CustomerReviews.Remove(customerReview);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerReviewExists(int id)
        {
            return _context.CustomerReviews.Any(e => e.Id == id);
        }
    }
}
