using Microsoft.AspNetCore.Mvc;
using OS.BeautyCenterWebUI.Models;
using OS.BeautyCenterWebUI.Models.Entities;
using System.ComponentModel;

namespace OS.BeautyCenterWebUI.Areas.Management.Controllers
{
    [DisplayName("Randevu")]
    public class AppointmentController : Controller
    {
        private readonly BeautyCenterDbContext _context;

        public AppointmentController(BeautyCenterDbContext context)
        {
            _context = context;
        }

        [DisplayName("Liste")]
        public IActionResult Index()
        {
            return View(_context.Appointments.Where(x => x.IsActive == true && x.IsDeleted == false).ToList());
        }

        [DisplayName("Yeni")]
        public IActionResult Create()
        {
            return View();
        }

        [DisplayName("Yeni")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment model)
        {
            model.MainPageId = _context.MainPages.FirstOrDefault().Id;
            if (ModelState.IsValid)
            {
                _context.Appointments.Add(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [DisplayName("Düzenle")]
        public IActionResult Edit(Guid id)
        {
            return View(_context.Appointments.Find(id));
        }

        [DisplayName("Düzenle")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Appointment model)
        {
            model.MainPageId = _context.MainPages.FirstOrDefault().Id;
            if (ModelState.IsValid)
            {
                _context.Appointments.Update(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public JsonResult Delete(Guid id)
        {
            _context.Appointments.Remove(_context.Appointments.Find(id));
            _context.SaveChanges();
            return Json(new { success = true });
        }
    }
}
