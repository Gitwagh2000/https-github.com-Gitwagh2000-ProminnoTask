using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prominno.Domain.Entities
{
    public class SellerSkill
    {
        public int SellerId { get; set; }

        public User Seller { get; set; }

        public int SkillId { get; set; }

        public Skill Skill { get; set; }
    }
}
