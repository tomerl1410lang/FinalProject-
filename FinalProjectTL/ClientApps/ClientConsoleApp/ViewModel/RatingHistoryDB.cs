using ViewModel;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class RatingHistoryDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new RatingHistory();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            RatingHistory rating = entity as RatingHistory;
            rating.Id = (int)reader["RatingHistoryID"];

            int userId = (int)reader["UserID"];
            rating.User = new UserDB().SelectById(userId);

            rating.Game = reader["GameID"] == DBNull.Value
                ? null : new GameDB().SelectById((int)reader["GameID"]);
            rating.EloRating = (int)reader["EloRating"];
            rating.RecordedAt = (DateTime)reader["RecordedAt"];
            rating.Notes = reader["Notes"] == DBNull.Value
                ? null : reader["Notes"].ToString();
            return rating;
        }

        public RatingHistoryList SelectAll()
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.RatingHistoryTbl";
            return new RatingHistoryList(base.Select());
        }

        public RatingHistory SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.RatingHistoryTbl WHERE RatingHistoryID = @RatingHistoryID";
            command.Parameters.Add("@RatingHistoryID", SqlDbType.Int).Value = id;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as RatingHistory;
            return null;
        }

        public RatingHistoryList SelectByUserId(int userId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.RatingHistoryTbl WHERE UserID = @UserID ORDER BY RecordedAt";
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
            return new RatingHistoryList(base.Select());
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            RatingHistory rating = entity as RatingHistory;

            string gameId = rating.Game == null
                ? "NULL" : rating.Game.Id.ToString();

            string notes = rating.Notes == null
                ? "NULL" : $"N'{rating.Notes.Replace("'", "''")}'";

            return $"INSERT INTO dbo.RatingHistoryTbl " +
                   $"(UserID, GameID, EloRating, Notes) " +
                   $"VALUES ({rating.User.Id}, {gameId}, " +
                   $"{rating.EloRating}, {notes})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            RatingHistory rating = entity as RatingHistory;

            string gameId = rating.Game == null
                ? "NULL" : rating.Game.Id.ToString();

            string notes = rating.Notes == null
                ? "NULL" : $"N'{rating.Notes.Replace("'", "''")}'";

            return $"UPDATE dbo.RatingHistoryTbl SET " +
                   $"UserID = {rating.User.Id}, " +
                   $"GameID = {gameId}, " +
                   $"EloRating = {rating.EloRating}, " +
                   $"Notes = {notes} " +
                   $"WHERE RatingHistoryID = {rating.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            RatingHistory rating = entity as RatingHistory;

            return $"DELETE FROM dbo.RatingHistoryTbl " +
                   $"WHERE RatingHistoryID = {rating.Id}";
        }
    }
}