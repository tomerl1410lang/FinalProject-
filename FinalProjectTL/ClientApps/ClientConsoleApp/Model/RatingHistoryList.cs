using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RatingHistoryList : List<RatingHistory>
    {
        public RatingHistoryList() { }

        public RatingHistoryList(IEnumerable<RatingHistory> list) : base(list) { }

        public RatingHistoryList(IEnumerable<BaseEntity> list)
            : base(list.Cast<RatingHistory>().ToList()) { }

        public List<RatingHistory> OrderByRecordedAt()
        {
            if (Count > 0)
                return this.OrderByDescending(rating => rating.RecordedAt).ToList();

            return null;
        }

        public List<RatingHistory> GetRatingsByUser(User user)
        {
            if (Count > 0)
                return this.FindAll(rating => rating.User.Id == user.Id).ToList();

            return null;
        }
    }
}
