using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Reflection : BaseEntity
    {
        private Game game;
        private string whatWentWell;
        private string difficulties;
        private string mainMistake;
        private string lessonLearned;
        private string nextTimeFocus;
        private DateTime createdAt;
        private DateTime? updatedAt;

        public Game Game
        {
            get { return game; }
            set { game = value; }
        }

        public string WhatWentWell
        {
            get { return whatWentWell; }
            set { whatWentWell = value; }
        }

        public string Difficulties
        {
            get { return difficulties; }
            set { difficulties = value; }
        }

        public string MainMistake
        {
            get { return mainMistake; }
            set { mainMistake = value; }
        }

        public string LessonLearned
        {
            get { return lessonLearned; }
            set { lessonLearned = value; }
        }

        public string NextTimeFocus
        {
            get { return nextTimeFocus; }
            set { nextTimeFocus = value; }
        }

        public DateTime CreatedAt
        {
            get { return createdAt; }
            set { createdAt = value; }
        }

        public DateTime? UpdatedAt
        {
            get { return updatedAt; }
            set { updatedAt = value; }
        }
    }
}