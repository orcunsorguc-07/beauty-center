using System.Drawing.Drawing2D;
using System.Drawing;

namespace KB.Helpers
{
    public class ImageOperations
    {
        private static IWebHostEnvironment _webHostEnvironment;
        public static IWebHostEnvironment SetWebHostEnvironment { set => _webHostEnvironment = value; }

        private static readonly string[] permittedExtensions = { ".jpg", ".jpeg", ".png" };

        private static string ImageUpload(IFormFile image)
        {
            if (image != null)
            {
                if (image.Length > 0)
                {
                    var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
                    if (!string.IsNullOrEmpty(ext) || permittedExtensions.Contains(ext))
                    {
                        var fileExt = ext.Split('.');
                        var fileName = DateTime.Now.ToString("ddMMyyyyHHmmss") + "_" + Path.GetRandomFileName().Replace(".", "") + "." + fileExt[fileExt.Length - 1];
                        var fileUrl = "images/" + fileName;
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);
                        using (var stream = System.IO.File.Create(filePath))
                        {
                            image.CopyTo(stream);
                        }
                        return fileUrl;
                    }
                    else
                        return "";
                }
                else
                    return "";
            }
            else
                return "";
        }

        private static string ImageUploadAndResize(IFormFile image, int width, int height, bool? keepOriginal = true)
        {
            if (image != null)
            {
                if (image.Length > 0)
                {
                    var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
                    if (!string.IsNullOrEmpty(ext) || permittedExtensions.Contains(ext))
                    {
                        var fileExt = ext.Split('.');
                        var orgFileName = DateTime.Now.ToString("ddMMyyyyHHmmss") + "_" + Path.GetRandomFileName().Replace(".", "");
                        var fileType = fileExt[fileExt.Length - 1];
                        var fileName = orgFileName + "." + fileType;
                        var resizedFileName = orgFileName + "_resized." + fileType;
                        var fileUrl = "images/" + resizedFileName;
                        var rootPath = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                        var filePath = Path.Combine(rootPath, fileName);
                        using (var stream = System.IO.File.Create(filePath))
                        {
                            image.CopyTo(stream);
                        }
                        ResizeImage(filePath, width, height, rootPath, resizedFileName);
                        if (keepOriginal == false)
                            File.Delete(filePath);
                        return fileUrl;
                    }
                    else
                        return "";
                }
                else
                    return "";
            }
            else
                return "";
        }

        private static void ResizeImage(string filePath, int width, int height, string rootPath, string fileName)
        {
            var resizedPath = Path.Combine(rootPath, fileName);
            using (var originalImage = Image.FromFile(filePath))
            {
                using (var resizedImage = new Bitmap(width, height))
                {
                    using (var graphics = Graphics.FromImage(resizedImage))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.DrawImage(originalImage, new Rectangle(0, 0, width, height));
                        resizedImage.Save(resizedPath, originalImage.RawFormat);
                    }
                }
            }
        }

        public static string Upload(IFormFile image) => ImageUpload(image);
        public static string UploadAndResize(IFormFile image, int width, int height, bool? keepOriginal = true) => ImageUploadAndResize(image, width, height, keepOriginal);
    }
}
