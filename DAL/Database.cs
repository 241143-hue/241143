using Microsoft.Data.Sqlite;

namespace WebApidemo.DAL
{
    public class Database
    {
        public static string ConnectionString = "Data source=Data/todo.db;";
        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            return conn;
        }

    }
}