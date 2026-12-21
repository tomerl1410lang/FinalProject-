using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GamesList : List<Game>
    {
        public GamesList() { }

        public GamesList(IEnumerable<Game> list) : base(list) { }

        public GamesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Game>().ToList()) { }

        public List<Game> OrderByPlayedAt()
        {
            if (Count > 0)
                return this.OrderByDescending(game => game.PlayedAt).ToList();

            return null;
        }

        public List<Game> GetGamesByUser(User user)
        {
            if (Count > 0)
                return this.FindAll(game => game.User.Id == user.Id).ToList();

            return null;
        }

        public List<Game> GetGamesByResult(string result)
        {
            if (Count > 0)
                return this.FindAll(game => game.GameResult == result).ToList();

            return null;
        }
    }
}