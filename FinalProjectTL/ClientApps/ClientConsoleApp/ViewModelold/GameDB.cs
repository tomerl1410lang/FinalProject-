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
    }
}
