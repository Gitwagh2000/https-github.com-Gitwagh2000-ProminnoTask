using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Application.DTOs.Product
{
    public class ProductResponseDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } 

        public string ProductDescription { get; set; } 

        public decimal TotalPrice { get; set; }

        public List<BrandResponseDto> Brands { get; set; } 
    }
}
