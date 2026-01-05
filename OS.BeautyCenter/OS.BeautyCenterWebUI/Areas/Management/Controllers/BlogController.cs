using KB.Helpers;
using Microsoft.AspNetCore.Mvc;
using OS.BeautyCenterWebUI.Models;
using OS.BeautyCenterWebUI.Models.Entities;
using System.ComponentModel;

namespace OS.BeautyCenterWebUI.Areas.Management.Controllers
{
    [DisplayName("Blog")]
    public class BlogController : Controller
    {
        private readonly BeautyCenterDbContext _context;

        public BlogController(BeautyCenterDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            ImageOperations.SetWebHostEnvironment = environment;
        }

        [DisplayName("Liste")]
        public IActionResult Index()
        {
            return View(_context.Blogs.Where(x => x.IsActive == true && x.IsDeleted == false).ToList());
        }

        [DisplayName("Yeni")]
        public IActionResult Create()
        {
            return View();
        }

        [DisplayName("Yeni")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Blog blog, IFormFile? Image, IFormFile? Image2, IFormFile? Image3)
        {
            blog.MainPageId = _context.MainPages.FirstOrDefault().Id;
            if (ModelState.IsValid)
            {
                blog.Image = ImageOperations.Upload(Image);
                blog.Image2 = ImageOperations.Upload(Image2);
                blog.Image3 = ImageOperations.Upload(Image3);
                _context.Blogs.Add(blog);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(blog);
        }

        [DisplayName("Düzenle")]
        public IActionResult Edit(Guid id)
        {
            return View(_context.Blogs.Find(id));
        }

        [DisplayName("Düzenle")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Blog blog, IFormFile? Image, IFormFile? Image2, IFormFile? Image3)
        {
            blog.MainPageId = _context.MainPages.FirstOrDefault().Id;
            if (ModelState.IsValid)
            {
                if (Image != null)
                    blog.Image = ImageOperations.Upload(Image);
                if (Image2 != null)
                    blog.Image2 = ImageOperations.Upload(Image2);
                if (Image3 != null)
                    blog.Image3 = ImageOperations.Upload(Image3);
                
                _context.Blogs.Update(blog);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(blog);
        }

        [DisplayName("Sil")]
        public JsonResult Delete(Guid id)
        {
            _context.Blogs.Remove(_context.Blogs.Find(id));
            _context.SaveChanges();
            return new JsonResult(new { success = true });
        }
    }
}
