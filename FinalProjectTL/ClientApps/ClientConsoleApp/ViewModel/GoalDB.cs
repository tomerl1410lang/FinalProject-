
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

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Goal goal = entity as Goal;

            string endDate = goal.EndDate.HasValue
                ? $"'{goal.EndDate.Value:yyyy-MM-dd}'"
                : "NULL";

            string goalType = goal.GoalType.Replace("'", "''");

            return $"INSERT INTO dbo.GoalsTbl " +
                   $"(UserID, GoalType, TargetValue, StartDate, EndDate, IsActive, IsCompleted) " +
                   $"VALUES ({goal.User.Id}, N'{goalType}', {goal.TargetValue}, " +
                   $"'{goal.StartDate:yyyy-MM-dd}', {endDate}, " +
                   $"{(goal.IsActive ? 1 : 0)}, {(goal.IsCompleted ? 1 : 0)})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Goal goal = entity as Goal;

            string endDate = goal.EndDate.HasValue
                ? $"'{goal.EndDate.Value:yyyy-MM-dd}'"
                : "NULL";

            string goalType = goal.GoalType.Replace("'", "''");

            return $"UPDATE dbo.GoalsTbl SET " +
                   $"UserID = {goal.User.Id}, " +
                   $"GoalType = N'{goalType}', " +
                   $"TargetValue = {goal.TargetValue}, " +
                   $"StartDate = '{goal.StartDate:yyyy-MM-dd}', " +
                   $"EndDate = {endDate}, " +
                   $"IsActive = {(goal.IsActive ? 1 : 0)}, " +
                   $"IsCompleted = {(goal.IsCompleted ? 1 : 0)} " +
                   $"WHERE GoalID = {goal.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Goal goal = entity as Goal;

            return $"DELETE FROM dbo.GoalsTbl WHERE GoalID = {goal.Id}";
        }

    }
}
