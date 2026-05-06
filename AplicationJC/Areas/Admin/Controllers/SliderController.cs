using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AplicationJC.DAL;
using AplicationJC.Models;
using AplicationJC.Areas.Admin.Models;


namespace AplicationJC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.ToListAsync();
            return View(sliders);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Slider slider)
        {
            if (!ModelState.IsValid) return View(slider);

            if (slider.ImageFile == null)
            {
                ModelState.AddModelError("", "Image required");
                return View(slider);
            }

            string fileName = Guid.NewGuid() + Path.GetExtension(slider.ImageFile.FileName);
            string path = Path.Combine(_env.WebRootPath, "uploads", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await slider.ImageFile.CopyToAsync(stream);
            }

            slider.ImageUrl = fileName;

            _context.Sliders.Add(slider);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            var data = await _context.Sliders.FindAsync(id);
            if (data == null) return NotFound();

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, Slider slider)
        {
            var exist = await _context.Sliders.FindAsync(id);
            if (exist == null) return NotFound();

            exist.Title = slider.Title;
            exist.Description = slider.Description;

            if (slider.ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(slider.ImageFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await slider.ImageFile.CopyToAsync(stream);
                }

                exist.ImageUrl = fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Sliders.FindAsync(id);
            if (data == null) return NotFound();

            _context.Sliders.Remove(data);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}