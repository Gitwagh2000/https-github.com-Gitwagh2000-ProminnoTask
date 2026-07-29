using Prominno.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Domain.Entities
{
    public class Skill : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<SellerSkill> SellerSkills { get; set; }
            = new List<SellerSkill>();
    }
}
