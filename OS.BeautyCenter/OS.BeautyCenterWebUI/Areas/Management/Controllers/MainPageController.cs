using KB.Helpers;
using Microsoft.AspNetCore.Mvc;
using OS.BeautyCenterWebUI.Models;
using OS.BeautyCenterWebUI.Models.Entities;
using System.ComponentModel;

namespace OS.BeautyCenterWebUI.Areas.Management.Controllers
{
    [DisplayName("Anasayfa")]
    public class MainPageController : Controller
    {
        private BeautyCenterDbContext _context;

        public MainPageController(BeautyCenterDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            ImageOperations.SetWebHostEnvironment = environment;
        }

        [DisplayName("Anasayfa Görüntüle")]   
        public IActionResult Index()
        {
            return View();
        }

        [DisplayName("Anasayfa Düzenle")]
        public IActionResult Edit()
        {
            return View(_context.MainPages.FirstOrDefault());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MainPage model, IFormFile? BannerImage, IFormFile? AboutImage, IFormFile? AppointmentImage, IFormFile? TestimonialImages)
        {
            if (ModelState.IsValid)
            {
                if (BannerImage != null)
                    model.BannerImage = ImageOperations.Upload(BannerImage);
                
                if (AboutImage != null)
                    model.AboutImage = ImageOperations.Upload(AboutImage);

                if (AppointmentImage != null)
                    model.AppointmentImage = ImageOperations.Upload(AppointmentImage);

                if (TestimonialImages != null)
                    model.TestimonialImages = ImageOperations.Upload(TestimonialImages);


                _context.MainPages.Update(model);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
