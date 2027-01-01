using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    public interface IImageStorageService
    {
        Task<string> SaveAsync(IFormFile file);
        void Delete(string fileName);
    }
}
