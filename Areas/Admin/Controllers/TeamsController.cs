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
    public class TeamsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public TeamsController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: Teams
        public async Task<IActionResult> Index()
        {
            return View(await _context.Teams.ToListAsync());
        }

        // GET: Teams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams
                .FirstOrDefaultAsync(m => m.Id == id);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // GET: Teams/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Teams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Slug,Image,PdfFile,Name,Surname,Profession,Facebook,Twitter,Linkedin,Email,Phone,PoBox,Description,About,Status,CreatedAt,UpdatedAt,DeletedAt")] Team team, IFormFile TeamImage, IFormFile? TeamPdfFile)
        {
            if (ModelState.IsValid)
            {
                if (TeamImage != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(TeamImage, "Uploads/TeamImages");
                    team.Image = uploadedFileName;
                }
                else
                {
                    ModelState.AddModelError("TeamImage", "Şəkil seçilməyib");
                }

                if (TeamPdfFile != null)
                {
                    string uploadedFileName = await _fileService.UploadFileAsync(TeamPdfFile, "Uploads/TeamPdfs");
                    team.PdfFile = uploadedFileName;
                }

                team.Status = (byte)(team.Status == 1 ? 1 : 0);

                _context.Add(team);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(team);
        }

        // GET: Teams/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams.FindAsync(id);
            if (team == null)
            {
                return NotFound();
            }
            return View(team);
        }

        // POST: Teams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Slug,Image,PdfFile,Name,Surname,Profession,Facebook,Twitter,Linkedin,Email,Phone,PoBox,Description,About,Status,CreatedAt,UpdatedAt,DeletedAt")] Team team, IFormFile? TeamImage, IFormFile? TeamPdfFile)
        {
            if (id != team.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Find old information from DB
                    var existingTeam = await _context.Teams.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (existingTeam == null)
                    {
                        return NotFound();
                    }

                    // If a new image is selected
                    if (TeamImage != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(TeamImage, "Uploads/TeamImages", existingTeam.Image);

                        team.Image = uploadedFileName;
                    }
                    else
                    {
                        team.Image = existingTeam.Image;
                    }

                    if (TeamPdfFile != null)
                    {
                        string uploadedFileName = await _fileService.UpdateFileAsync(TeamPdfFile, "Uploads/TeamPdfs", existingTeam.PdfFile);

                        team.PdfFile = uploadedFileName;
                    }
                    else
                    {
                        team.PdfFile = existingTeam.PdfFile;
                    }

                    team.Status = (byte)(team.Status == 1 ? 1 : 0);

                    _context.Update(team);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TeamExists(team.Id))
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
            return View(team);
        }

        // GET: Teams/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams
                .FirstOrDefaultAsync(m => m.Id == id);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // POST: Teams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team != null)
            {
                if (!string.IsNullOrEmpty(team.Image))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/TeamImages", team.Image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Teams.Remove(team);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TeamExists(int id)
        {
            return _context.Teams.Any(e => e.Id == id);
        }
    }
}
