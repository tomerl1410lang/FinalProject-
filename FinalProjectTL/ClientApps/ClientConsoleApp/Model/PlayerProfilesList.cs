using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PlayerProfilesList : List<PlayerProfile>
    {
        public PlayerProfilesList() { }

        public PlayerProfilesList(IEnumerable<PlayerProfile> list)
            : base(list) { }

        public PlayerProfilesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<PlayerProfile>().ToList()) { }
    }
}