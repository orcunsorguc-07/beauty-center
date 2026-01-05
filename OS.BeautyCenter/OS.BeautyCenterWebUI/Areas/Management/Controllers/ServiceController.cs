using KB.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OS.BeautyCenterWebUI.Models;
using OS.BeautyCenterWebUI.Models.Entities;
using System.ComponentModel;

namespace OS.BeautyCenterWebUI.Areas.Management.Controllers
{
    [DisplayName("Hizmet")]
    public class ServiceController : Controller
    {
        private readonly BeautyCenterDbContext _context;

        public ServiceController(BeautyCenterDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            ImageOperations.SetWebHostEnvironment = environment;
        }

        [DisplayName("Liste")]
        public IActionResult Index()
        {
            return View(_context.Services.Where(x => x.IsActive == true && x.IsDeleted == false).ToList());
        }

        [DisplayName("Yeni")]
        public IActionResult Create()
        {
            return View();
        }

        [DisplayName("Yeni")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Service service, IFormFile? Icon)
        {
            service.MainPageId = _context.MainPages.FirstOrDefault().Id;
            if (ModelState.IsValid)
            {
                service.Icon = ImageOperations.Upload(Icon);
                _context.Services.Add(service);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        [DisplayName("Düzenle")]
        public IActionResult Edit(Guid id)
        {
            return View(_context.Services.Find(id));
        }

        [DisplayName("Düzenle")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Service service, IFormFile? Icon)
        {
            service.MainPageId = _context.MainPages.FirstOrDefault().Id;
            if (ModelState.IsValid)
            {
                if (Icon != null)
                {
                    service.Icon = ImageOperations.Upload(Icon);
                }
                _context.Services.Update(service);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        [HttpPost]
        public JsonResult Delete(Guid id)
        {
            _context.Services.Remove(_context.Services.Find(id));
            _context.SaveChanges();
            return new JsonResult(new { success = true });
        }
    }
}
