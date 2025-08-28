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
    public class OffersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public OffersController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: Offers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Offers.ToListAsync());
        }

        // GET: Offers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offer = await _context.Offers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offer == null)
            {
                return NotFound();
            }

            return View(offer);
        }

        // GET: Offers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Offers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Image,Video,Status,CreatedAt,UpdatedAt,DeletedAt")] Offer offer, IFormFile OfferImage, IFormFile OfferVideo)
        {
            if (ModelState.IsValid)
            {
                if (OfferImage != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(OfferImage, "Uploads/OfferImages");
                    offer.Image = uploadedFileName;
                }
                else
                {
                    ModelState.AddModelError("OfferImage", "Şəkil seçilməyib");
                }

                if (OfferVideo != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(OfferVideo, "Uploads/OfferVideos");
                    offer.Video = uploadedFileName;
                }
                else
                {
                    ModelState.AddModelError("OfferVideo", "Video seçilməyib");
                }

                offer.Status = (byte)(offer.Status == 1 ? 1 : 0);

                _context.Add(offer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(offer);
        }

        // GET: Offers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offer = await _context.Offers.FindAsync(id);
            if (offer == null)
            {
                return NotFound();
            }
            return View(offer);
        }

        // POST: Offers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Image,Video,Status,CreatedAt,UpdatedAt,DeletedAt")] Offer offer, IFormFile? OfferImage, IFormFile? OfferVideo)
        {
            if (id != offer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Find old information from DB
                    var existingOffer = await _context.Offers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (existingOffer == null)
                    {
                        return NotFound();
                    }

                    // If a new image is selected
                    if (OfferImage != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(OfferImage, "Uploads/OfferImages", existingOffer.Image);

                        offer.Image = uploadedFileName;
                    }
                    else
                    {
                        offer.Image = existingOffer.Image;
                    }

                    // If a new video is selected
                    if (OfferVideo != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(OfferVideo, "Uploads/OfferVideos", existingOffer.Video);

                        offer.Video = uploadedFileName;
                    }
                    else
                    {
                        offer.Video = existingOffer.Image;
                    }

                    offer.Status = (byte)(offer.Status == 1 ? 1 : 0);

                    _context.Update(offer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OfferExists(offer.Id))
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
            return View(offer);
        }

        // GET: Offers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offer = await _context.Offers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offer == null)
            {
                return NotFound();
            }

            return View(offer);
        }

        // POST: Offers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var offer = await _context.Offers.FindAsync(id);
            if (offer != null)
            {
                if (!string.IsNullOrEmpty(offer.Image))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/OfferImages", offer.Image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                if (!string.IsNullOrEmpty(offer.Video))
                {
                    string videoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/OfferVideos", offer.Video);
                    if (System.IO.File.Exists(videoPath))
                    {
                        System.IO.File.Delete(videoPath);
                    }
                }
                _context.Offers.Remove(offer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OfferExists(int id)
        {
            return _context.Offers.Any(e => e.Id == id);
        }
    }
}
