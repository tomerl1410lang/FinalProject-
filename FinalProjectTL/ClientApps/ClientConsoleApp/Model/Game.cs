using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Game : BaseEntity
    {
        private User user;
        private DateTime playedAt;
        private string playerColor;
        private int? opponentElo;
        private string gameResult;
        private string movesPgn;
        private DateTime createdAt;

        public User User
        {
            get { return user; }
            set { user = value; }
        }

        public DateTime PlayedAt
        {
            get { return playedAt; }
            set { playedAt = value; }
        }

        public string PlayerColor
        {
            get { return playerColor; }
            set { playerColor = value; }
        }

        public int? OpponentElo
        {
            get { return opponentElo; }
            set { opponentElo = value; }
        }

        public string GameResult
        {
            get { return gameResult; }
            set { gameResult = value; }
        }

        public string MovesPgn
        {
            get { return movesPgn; }
            set { movesPgn = value; }
        }

        public DateTime CreatedAt
        {
            get { return createdAt; }
            set { createdAt = value; }
        }
    }
}