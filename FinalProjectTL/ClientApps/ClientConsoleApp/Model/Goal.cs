using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Goal : BaseEntity
    {
        private User user;
        private string goalType;
        private int targetValue;
        private DateTime startDate;
        private DateTime? endDate;
        private bool isActive;
        private bool isCompleted;
        private DateTime createdAt;

        public User User
        {
            get { return user; }
            set { user = value; }
        }

        public string GoalType
        {
            get { return goalType; }
            set { goalType = value; }
        }

        public int TargetValue
        {
            get { return targetValue; }
            set { targetValue = value; }
        }

        public DateTime StartDate
        {
            get { return startDate; }
            set { startDate = value; }
        }

        public DateTime? EndDate
        {
            get { return endDate; }
            set { endDate = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }

        public bool IsCompleted
        {
            get { return isCompleted; }
            set { isCompleted = value; }
        }

        public DateTime CreatedAt
        {
            get { return createdAt; }
            set { createdAt = value; }
        }
    }
}
