using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.DTOs.Product
{
    public class BrandRequestDto
    {
        public string BrandName { get; set; } 

        public string Detail { get; set; } 

        public decimal Price { get; set; }

        public IFormFile Image { get; set; } = default!;
    }
}
