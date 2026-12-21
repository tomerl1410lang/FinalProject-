using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RatingHistory : BaseEntity
    {
        private User user;
        private Game game;
        private int eloRating;
        private DateTime recordedAt;
        private string notes;

        public User User
        {
            get { return user; }
            set { user = value; }
        }

        public Game Game
        {
            get { return game; }
            set { game = value; }
        }

        public int EloRating
        {
            get { return eloRating; }
            set { eloRating = value; }
        }

        public DateTime RecordedAt
        {
            get { return recordedAt; }
            set { recordedAt = value; }
        }

        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }
    }
}
