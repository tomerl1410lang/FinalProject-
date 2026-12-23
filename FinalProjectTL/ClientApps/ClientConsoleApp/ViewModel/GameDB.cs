
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GameDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Game();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Game game = entity as Game;
            game.Id = (int)reader["GameID"];
            int userId = (int)reader["UserID"];
            game.User = new UserDB().SelectById(userId);
            game.PlayedAt = (DateTime)reader["PlayedAt"];
            game.PlayerColor = reader["PlayerColor"].ToString();
            game.OpponentElo = reader["OpponentElo"] == DBNull.Value
                ? (int?)null : (int)reader["OpponentElo"];
            game.GameResult = reader["GameResult"].ToString();
            game.MovesPgn = reader["MovesPgn"] == DBNull.Value
                ? null : reader["MovesPgn"].ToString();
            game.CreatedAt = (DateTime)reader["CreatedAt"];
            return game;
        }

        public GamesList SelectAll()
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.GamesTbl";
            return new GamesList(base.Select());
        }

        public Game SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.GamesTbl WHERE GameID = @GameID";
            command.Parameters.Add("@GameID", SqlDbType.Int).Value = id;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Game;
            return null;
        }

        public GamesList SelectByUserId(int userId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.GamesTbl WHERE UserID = @UserID ORDER BY PlayedAt DESC";
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
            return new GamesList(base.Select());
        }
        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Game game = entity as Game;

            string opponentElo = game.OpponentElo.HasValue
                ? game.OpponentElo.Value.ToString()
                : "NULL";

            string moves = game.MovesPgn == null
                ? "NULL"
                : $"N'{game.MovesPgn.Replace("'", "''")}'";

            return $"INSERT INTO dbo.GamesTbl " +
                   $"(UserID, PlayedAt, PlayerColor, OpponentElo, GameResult, MovesPgn, CreatedAt) " +
                   $"VALUES ({game.User.Id}, '{game.PlayedAt:yyyy-MM-dd HH:mm:ss}', " +
                   $"N'{game.PlayerColor}', {opponentElo}, N'{game.GameResult}', " +
                   $"{moves}, '{game.CreatedAt:yyyy-MM-dd HH:mm:ss}')";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Game game = entity as Game;

            string opponentElo = game.OpponentElo.HasValue
                ? game.OpponentElo.Value.ToString()
                : "NULL";

            string moves = game.MovesPgn == null
                ? "NULL"
                : $"N'{game.MovesPgn.Replace("'", "''")}'";

            return $"UPDATE dbo.GamesTbl SET " +
                   $"UserID = {game.User.Id}, " +
                   $"PlayedAt = '{game.PlayedAt:yyyy-MM-dd HH:mm:ss}', " +
                   $"PlayerColor = N'{game.PlayerColor}', " +
                   $"OpponentElo = {opponentElo}, " +
                   $"GameResult = N'{game.GameResult}', " +
                   $"MovesPgn = {moves} " +
                   $"WHERE GameID = {game.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Game game = entity as Game;

            return $"DELETE FROM dbo.GamesTbl WHERE GameID = {game.Id}";
        }
    }
}
