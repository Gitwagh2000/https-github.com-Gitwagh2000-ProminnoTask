using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.DTOs.Product
{
    public class CreateProductDto
    {
        public string ProductName { get; set; } 

        public string ProductDescription { get; set; }

        public List<string> BrandNames { get; set; } = new();

        public List<string> Details { get; set; } = new();

        public List<decimal> Prices { get; set; } = new();

        public List<IFormFile> Images { get; set; } = new();
    }
}
