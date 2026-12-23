
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class PlayerProfileDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new PlayerProfile();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            PlayerProfile profile = entity as PlayerProfile;
            profile.Id = (int)reader["ProfileID"];
            int userId = (int)reader["UserID"];
            profile.User = new UserDB().SelectById(userId);
            profile.ChessStyle = reader["ChessStyle"].ToString();
            profile.DailyGameTarget = (int)reader["DailyGameTarget"];
            profile.CreatedAt = (System.DateTime)reader["CreatedAt"];
            return profile;
        }

        public PlayerProfilesList SelectAll()
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.PlayerProfilesTbl";
            return new PlayerProfilesList(base.Select());
        }

        public PlayerProfile SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.PlayerProfilesTbl WHERE ProfileID = @ProfileID";
            command.Parameters.Add("@ProfileID", SqlDbType.Int).Value = id;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as PlayerProfile;
            return null;
        }

        public PlayerProfile SelectByUserId(int userId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.PlayerProfilesTbl WHERE UserID = @UserID";
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as PlayerProfile;
            return null;
        }
        protected override string CreateInsertSQL(BaseEntity entity)
        {
            PlayerProfile profile = entity as PlayerProfile;

            string chessStyle = profile.ChessStyle.Replace("'", "''");

            return $"INSERT INTO dbo.PlayerProfilesTbl " +
                   $"(UserID, ChessStyle, DailyGameTarget) " +
                   $"VALUES ({profile.User.Id}, N'{chessStyle}', " +
                   $"{profile.DailyGameTarget})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            PlayerProfile profile = entity as PlayerProfile;

            string chessStyle = profile.ChessStyle.Replace("'", "''");

            return $"UPDATE dbo.PlayerProfilesTbl SET " +
                   $"UserID = {profile.User.Id}, " +
                   $"ChessStyle = N'{chessStyle}', " +
                   $"DailyGameTarget = {profile.DailyGameTarget} " +
                   $"WHERE ProfileID = {profile.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            PlayerProfile profile = entity as PlayerProfile;

            return $"DELETE FROM dbo.PlayerProfilesTbl " +
                   $"WHERE ProfileID = {profile.Id}";
        }
    }

}

