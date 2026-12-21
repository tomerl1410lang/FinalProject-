using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GoalsList : List<Goal>
    {
        public GoalsList() { }

        public GoalsList(IEnumerable<Goal> list) : base(list) { }

        public GoalsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Goal>().ToList()) { }

        public List<Goal> GetGoalsByUser(User user)
        {
            if (Count > 0)
                return this.FindAll(goal => goal.User.Id == user.Id).ToList();

            return null;
        }

        public List<Goal> GetActiveGoals(User user)
        {
            if (Count > 0)
                return this.FindAll(goal =>
                    goal.User.Id == user.Id && goal.IsActive).ToList();

            return null;
        }
    }
}
