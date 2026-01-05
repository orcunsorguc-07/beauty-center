using Microsoft.AspNetCore.Mvc;
using OS.BeautyCenterWebUI.Models;
using OS.BeautyCenterWebUI.Models.Entities;
using System.ComponentModel;

namespace OS.BeautyCenterWebUI.Areas.Management.Controllers
{
    [DisplayName("Kullanıcı")]
    public class UserController : Controller
    {

        private readonly BeautyCenterDbContext _context;

        public UserController(BeautyCenterDbContext context)
        {
            _context = context;
        }

        [DisplayName("Liste")]
        public IActionResult Index()
        {
            return View();
        }

        [DisplayName("Yeni")]
        public IActionResult Create()
        {
            return View();
        }

        [DisplayName("Yeni")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        [DisplayName("Düzenle")]
        public IActionResult Edit(Guid id)
        {
            var user = _context.Users.Find(id);
            return View(user);
        }

        [DisplayName("Düzenle")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Update(user);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        [HttpPost]
        public JsonResult Delete(Guid id)
        {
            User user = _context.Users.Find(id);
            user.IsActive = false;
            user.IsDeleted = true;
            _context.Users.Update(user);
            _context.SaveChanges();
            return new JsonResult(new { succcess = true });
        }
    }
}
