using ClientConsoleApp.ViewModel;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GoalDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Goal();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Goal goal = entity as Goal;
            goal.Id = (int)reader["GoalID"];
            int userId = (int)reader["UserID"];
            goal.User = new UserDB().SelectById(userId);
            goal.GoalType = reader["GoalType"].ToString();
            goal.TargetValue = (int)reader["TargetValue"];
            goal.StartDate = (DateTime)reader["StartDate"];
            goal.EndDate = reader["EndDate"] == DBNull.Value
                ? (DateTime?)null : (DateTime)reader["EndDate"];
            goal.IsActive = (bool)reader["IsActive"];
            goal.IsCompleted = (bool)reader["IsCompleted"];
            goal.CreatedAt = (DateTime)reader["CreatedAt"];
            return goal;
        }

        public GoalsList SelectAll()
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.GoalsTbl";
            return new GoalsList(base.Select());
        }

        public Goal SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.GoalsTbl WHERE GoalID = @GoalID";
            command.Parameters.Add("@GoalID", SqlDbType.Int).Value = id;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Goal;
            return null;
        }

        public GoalsList SelectByUserId(int userId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.GoalsTbl WHERE UserID = @UserID ORDER BY CreatedAt DESC";
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
            return new GoalsList(base.Select());
        }

        public GoalsList SelectActiveByUserId(int userId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.GoalsTbl WHERE UserID = @UserID AND IsActive = 1 ORDER BY CreatedAt DESC";
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
            return new GoalsList(base.Select());
        }
    }
}
