using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PlayerProfile : BaseEntity
    {
        private User user;
        private string chessStyle;
        private int dailyGameTarget;
        private DateTime createdAt;

        public User User
        {
            get { return user; }
            set { user = value; }
        }

        public string ChessStyle
        {
            get { return chessStyle; }
            set { chessStyle = value; }
        }

        public int DailyGameTarget
        {
            get { return dailyGameTarget; }
            set { dailyGameTarget = value; }
        }

        public DateTime CreatedAt
        {
            get { return createdAt; }
            set { createdAt = value; }
        }
    }
}