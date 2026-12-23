using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new User();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = entity as User;
            user.Id = (int)reader["UserID"];
            user.Username = reader["Username"].ToString();
            user.Email = reader["Email"].ToString();
            user.PasswordHash = reader["PasswordHash"].ToString();
            user.UserRole = reader["UserRole"].ToString();
            user.CreatedAt = (System.DateTime)reader["CreatedAt"];
            user.IsActive = (bool)reader["IsActive"];
            return user;
        }

        public UsersList SelectAll()
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.UsersTbl";
            return new UsersList(base.Select());
        }

        public User SelectById(int id)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.UsersTbl WHERE UserID = @UserID";
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = id;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as User;
            return null;
        }

        public User SelectByUsername(string username)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.UsersTbl WHERE Username = @Username";
            command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as User;
            return null;
        }

        public User SelectByEmail(string email)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT * FROM dbo.UsersTbl WHERE Email = @Email";
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email;

            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as User;
            return null;
        }
      

        protected override string CreateInsertSQL(BaseEntity entity)
        {
            User user = entity as User;

            string username = user.Username.Replace("'", "''");
            string email = user.Email.Replace("'", "''");
            string passwordHash = user.PasswordHash.Replace("'", "''");
            string role = user.UserRole.Replace("'", "''");

            return $"INSERT INTO dbo.UsersTbl " +
                   $"(Username, Email, PasswordHash, UserRole, IsActive) " +
                   $"VALUES (N'{username}', N'{email}', N'{passwordHash}', " +
                   $"N'{role}', {(user.IsActive ? 1 : 0)})";
        }

        protected override string CreateUpdateSQL(BaseEntity entity)
        {
            User user = entity as User;

            string username = user.Username.Replace("'", "''");
            string email = user.Email.Replace("'", "''");
            string passwordHash = user.PasswordHash.Replace("'", "''");
            string role = user.UserRole.Replace("'", "''");

            return $"UPDATE dbo.UsersTbl SET " +
                   $"Username = N'{username}', " +
                   $"Email = N'{email}', " +
                   $"PasswordHash = N'{passwordHash}', " +
                   $"UserRole = N'{role}', " +
                   $"IsActive = {(user.IsActive ? 1 : 0)} " +
                   $"WHERE UserID = {user.Id}";
        }

        protected override string CreateDeleteSQL(BaseEntity entity)
        {
            User user = entity as User;

            return $"DELETE FROM dbo.UsersTbl WHERE UserID = {user.Id}";
        }

    }
}
