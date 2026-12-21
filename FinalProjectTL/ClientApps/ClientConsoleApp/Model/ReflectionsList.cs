using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ReflectionsList : List<Reflection>
    {
        public ReflectionsList() { }

        public ReflectionsList(IEnumerable<Reflection> list) : base(list) { }

        public ReflectionsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Reflection>().ToList()) { }

        public List<Reflection> OrderByCreatedAt()
        {
            if (Count > 0)
                return this.OrderByDescending(reflection => reflection.CreatedAt).ToList();

            return null;
        }

        public Reflection GetByGame(Game game)
        {
            if (Count > 0)
                return this.Find(reflection => reflection.Game.Id == game.Id);

            return null;
        }
    }
}
