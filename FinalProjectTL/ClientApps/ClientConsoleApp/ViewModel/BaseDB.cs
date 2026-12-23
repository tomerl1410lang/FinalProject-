using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    public abstract class BaseDB
    {
        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        protected List<BaseEntity> inserted = new List<BaseEntity>();
        protected List<BaseEntity> updated = new List<BaseEntity>();
        protected List<BaseEntity> deleted = new List<BaseEntity>();

        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);

        protected abstract string CreateInsertSQL(BaseEntity entity);
        protected abstract string CreateUpdateSQL(BaseEntity entity);
        protected abstract string CreateDeleteSQL(BaseEntity entity);

        public BaseDB()
        {
            string connectionString =
                @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ChessPathDB;Integrated Security=True;Connect Timeout=30;";

            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();

            try
            {
                command.Connection = connection;
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader = null;
                }

                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            return list;
        }

        public virtual void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = NewEntity();

            if (entity != null && entity.GetType() == reqEntity.GetType())
                inserted.Add(entity);
        }

        public virtual void Update(BaseEntity entity)
        {
            BaseEntity reqEntity = NewEntity();

            if (entity != null && entity.GetType() == reqEntity.GetType())
                updated.Add(entity);
        }

        public virtual void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = NewEntity();

            if (entity != null && entity.GetType() == reqEntity.GetType())
                deleted.Add(entity);
        }

        public int SaveChanges()
        {
            int recordsAffected = 0;

            try
            {
                connection.Open();

                foreach (BaseEntity item in inserted)
                {
                    command.Parameters.Clear();
                    command.CommandText = CreateInsertSQL(item);
                    recordsAffected += command.ExecuteNonQuery();

                    command.CommandText = "SELECT SCOPE_IDENTITY()";
                    object scalar = command.ExecuteScalar();

                    if (scalar != null && scalar != DBNull.Value)
                        item.Id = Convert.ToInt32(scalar);
                }

                foreach (BaseEntity item in updated)
                {
                    command.Parameters.Clear();
                    command.CommandText = CreateUpdateSQL(item);
                    recordsAffected += command.ExecuteNonQuery();
                }

                foreach (BaseEntity item in deleted)
                {
                    command.Parameters.Clear();
                    command.CommandText = CreateDeleteSQL(item);
                    recordsAffected += command.ExecuteNonQuery();
                }

                inserted.Clear();
                updated.Clear();
                deleted.Clear();
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            return recordsAffected;
        }
    }
}