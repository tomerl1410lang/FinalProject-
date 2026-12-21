using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public abstract class BaseDB
    {
        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        // Every derived DB class must create and fill its own Model type.
        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);

        public BaseDB()
        {
            // Uses the LocalDB instance and database created by CreateChessPathDB.sql.
            string connectionString =
                @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ChessPathDB;Integrated Security=True;Connect Timeout=30;";

            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        // Runs the SELECT command set by the derived class.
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
                System.Diagnostics.Debug.WriteLine("Database SELECT error: " + e.Message);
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
    }
}
