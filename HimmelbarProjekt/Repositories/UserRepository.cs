using HimmelbarProjekt.DB;
using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using System.Data;


namespace HimmelbarProjekt.Repositories
{
    public class UserRepository : IUserRepository
    {
        //Injector databaseFactory
        IDatabaseFactory factory;

        public UserRepository(IDatabaseFactory factory)
        {
            this.factory = factory;
        }

        //metode til at oprette en user
        public void CreateUser(UserModel user)
        {

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

             
            command.CommandText = @"INSERT INTO User(Username, Password, Role) Values (@Username, @Password, @Role)";
            
            IDbDataParameter nameParameter = command.CreateParameter();
            nameParameter.ParameterName = "@Username";
            nameParameter.DbType = DbType.String;
            nameParameter.Value = user.username;
            command.Parameters.Add(nameParameter);

            IDbDataParameter passwordParameter = command.CreateParameter();
            passwordParameter.ParameterName = "@Password";
            passwordParameter.DbType = DbType.String;
            passwordParameter.Value = user.password;
            command.Parameters.Add(passwordParameter);

            IDbDataParameter roleParameter = command.CreateParameter();
            roleParameter.ParameterName = "@Role";
            roleParameter.DbType = DbType.String;
            roleParameter.Value = user.role;
            command.Parameters.Add(roleParameter);
            

            command.ExecuteNonQuery();




        }


        //mtode til at hente alle users
        public List<UserModel> ReadAllUsers()
        {
            List<UserModel> users = new List<UserModel>();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM USER";

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("UserId"));
                string username = reader.GetString(reader.GetOrdinal("Username"));
                string password = reader.GetString(reader.GetOrdinal("Password"));
                string role = reader.GetString(reader.GetOrdinal("Role"));

                
                UserModel user = new UserModel();
                user.userId = id;
                user.username = username;
                user.password = password;
                user.role = role;
                
                users.Add(user);
                
            }

            return users;
        }
    }
}
