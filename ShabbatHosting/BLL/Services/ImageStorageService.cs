using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ImageStorageService: IImageStorageService
    {
        private readonly string _folder;
        public ImageStorageService(string folder)
        {
            _folder = folder;
        }
        public async Task<string> SaveAsync(IFormFile file)
        {
            // בדיקת סוג הקובץ
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext))
                throw new ArgumentException("מותר להעלות רק תמונות מסוג jpg, png או webp");
            // בדיקת גודל: עד 5MB
            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("הקובץ גדול מדי, מותר עד 5MB");
            // יוצר את התיקייה אם היא עוד לא קיימת
            Directory.CreateDirectory(_folder);
            // שם אקראי, כדי שתמונות לא ידרסו זו את זו
            var fileName = Guid.NewGuid() + ext;
            using(var stream=File.Create(Path.Combine(_folder, fileName)))
            {
                await file.CopyToAsync(stream);
            }
            return fileName;
        }
        public void Delete(string fileName)
        {
            File.Delete(Path.Combine(_folder, fileName));
        }
    }
}
