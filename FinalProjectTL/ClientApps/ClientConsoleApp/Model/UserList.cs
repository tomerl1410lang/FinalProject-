using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UsersList : List<User>
    {
        public UsersList() { }

        public UsersList(IEnumerable<User> list) : base(list) { }

        public UsersList(IEnumerable<BaseEntity> list)
            : base(list.Cast<User>().ToList()) { }

        public List<User> OrderByUsername()
        {
            if (Count > 0)
                return this.OrderBy(user => user.Username).ToList();

            return null;
        }

        public User GetByUsername(string username)
        {
            return this.Find(user => user.Username == username);
        }
    }
}