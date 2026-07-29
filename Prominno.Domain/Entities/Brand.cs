using Prominno.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Domain.Entities
{
    public class Brand : BaseEntity
    {
        public int ProductId { get; set; }

        public Product Product { get; set; }

        public string BrandName { get; set; } = string.Empty;

        public string Detail { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}
