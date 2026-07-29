using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.Interfaces
{
    public interface IFileService
    {
        Task<string> UploadBrandImageAsync(IFormFile file);
    }
}
