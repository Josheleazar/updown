using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using updown.Models;

namespace updown.Controllers
{
    public class FileController : Controller
    {
        private readonly string _path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                if (!Directory.Exists(_path))
                {
                    Directory.CreateDirectory(_path);
                }
            }
            var filePath = Path.Combine(_path, file.FileName);
            Console.WriteLine($"Uploading file to: {filePath}");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            ViewBag.Message = "File uploaded succesfully";
            return View("Index");
        }

        public IActionResult Download(string fileName) 
        {
            var filePath = Path.Combine(_path, fileName);
            if (System.IO.File.Exists(filePath)) {
                var contentType = "application/octet-stream";
                return File(System.IO.File.ReadAllBytes(filePath), contentType, fileName);
            }
            return NotFound();
        }
    }
}
