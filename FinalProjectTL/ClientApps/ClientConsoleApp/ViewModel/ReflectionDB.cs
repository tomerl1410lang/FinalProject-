using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ReflectionDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Reflection();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Reflection reflection = entity as Reflection;
            reflection.Id = (int)reader["ReflectionID"];
            int gameId = (int)reader["GameID"];
            reflection.Game = new GameDB().SelectById(gameId);
            reflection.WhatWentWell = reader["WhatWentWell"] == DBNull.Value
                ? null : reader["WhatWentWell"].ToString();
            reflection.Difficulties = reader["Difficulties"] == DBNull.Value
                ? null : reader["Difficulties"].ToString();
            reflection.MainMistake = reader["MainMistake"] == DBNull.Value
                ? null : reader["MainMistake"].ToString();
            reflection.LessonLearned = reader["LessonLearned"] == DBNull.Value
                ? null : reader["LessonLearned"].ToString();
            reflection.NextTimeFocus = reader["NextTimeFocus"] == DBNull.Value
                ? null : reader["NextTimeFocus"].ToString();
            reflection.CreatedAt = (DateTime)reader["CreatedAt"];
            reflection.UpdatedAt = reader["UpdatedAt"] == DBNull.Value
                ? (DateTime?)null : (DateTime)reader["UpdatedAt"];
            return reflection;
        }

        public ReflectionsList SelectAll()
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.ReflectionsTbl";
            return new ReflectionsList(base.Select());
        }

        public Reflection SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.ReflectionsTbl WHERE ReflectionID = @ReflectionID";
            command.Parameters.Add("@ReflectionID", SqlDbType.Int).Value = id;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Reflection;
            return null;
        }

        public Reflection SelectByGameId(int gameId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.ReflectionsTbl WHERE GameID = @GameID";
            command.Parameters.Add("@GameID", SqlDbType.Int).Value = gameId;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Reflection;
            return null;
        }

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            Reflection reflection = entity as Reflection;

            string fields =
                $"GameID = {reflection.Game.Id}";

            string whatWentWell = reflection.WhatWentWell == null ? "NULL" :
                $"N'{reflection.WhatWentWell.Replace("'", "''")}'";

            string difficulties = reflection.Difficulties == null ? "NULL" :
                $"N'{reflection.Difficulties.Replace("'", "''")}'";

            string mainMistake = reflection.MainMistake == null ? "NULL" :
                $"N'{reflection.MainMistake.Replace("'", "''")}'";

            string lessonLearned = reflection.LessonLearned == null ? "NULL" :
                $"N'{reflection.LessonLearned.Replace("'", "''")}'";

            string nextTimeFocus = reflection.NextTimeFocus == null ? "NULL" :
                $"N'{reflection.NextTimeFocus.Replace("'", "''")}'";

            return $"INSERT INTO dbo.ReflectionsTbl " +
                   $"(GameID, WhatWentWell, Difficulties, MainMistake, LessonLearned, NextTimeFocus) " +
                   $"VALUES ({reflection.Game.Id}, {whatWentWell}, {difficulties}, " +
                   $"{mainMistake}, {lessonLearned}, {nextTimeFocus})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            Reflection reflection = entity as Reflection;

            string whatWentWell = reflection.WhatWentWell == null ? "NULL" :
                $"N'{reflection.WhatWentWell.Replace("'", "''")}'";

            string difficulties = reflection.Difficulties == null ? "NULL" :
                $"N'{reflection.Difficulties.Replace("'", "''")}'";

            string mainMistake = reflection.MainMistake == null ? "NULL" :
                $"N'{reflection.MainMistake.Replace("'", "''")}'";

            string lessonLearned = reflection.LessonLearned == null ? "NULL" :
                $"N'{reflection.LessonLearned.Replace("'", "''")}'";

            string nextTimeFocus = reflection.NextTimeFocus == null ? "NULL" :
                $"N'{reflection.NextTimeFocus.Replace("'", "''")}'";

            return $"UPDATE dbo.ReflectionsTbl SET " +
                   $"GameID = {reflection.Game.Id}, " +
                   $"WhatWentWell = {whatWentWell}, " +
                   $"Difficulties = {difficulties}, " +
                   $"MainMistake = {mainMistake}, " +
                   $"LessonLearned = {lessonLearned}, " +
                   $"NextTimeFocus = {nextTimeFocus}, " +
                   $"UpdatedAt = SYSDATETIME() " +
                   $"WHERE ReflectionID = {reflection.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            Reflection reflection = entity as Reflection;

            return $"DELETE FROM dbo.ReflectionsTbl " +
                   $"WHERE ReflectionID = {reflection.Id}";
        }

    }
}
