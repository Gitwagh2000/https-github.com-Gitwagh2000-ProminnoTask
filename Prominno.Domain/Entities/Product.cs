using Prominno.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Domain.Entities
{
    public class Product : BaseEntity
    {
        public int SellerId { get; set; }

        public User Seller { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty;

        public ICollection<Brand> Brands { get; set; }
            = new List<Brand>();
    }
}
