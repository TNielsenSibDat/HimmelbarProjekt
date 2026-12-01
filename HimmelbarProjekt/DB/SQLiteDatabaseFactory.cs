using Microsoft.Data.Sqlite;
using System.Data;

namespace HimmelbarProjekt.DB
{
    public class SQLiteDatabaseFactory : IDatabaseFactory
    {


        readonly string connectionString;

        //Injector connectionstring gennem constructor
        public SQLiteDatabaseFactory(string connectionString)
        {
            this.connectionString = $"Data Source={connectionString}";
        }

        //metode til at oprette en connection som vi bruger til at kommunikere med vores database
        public IDbConnection CreateConnection()
        {
            IDbConnection connection = new SqliteConnection(connectionString);
            connection.Open();
            return connection;
        }
    }

}


