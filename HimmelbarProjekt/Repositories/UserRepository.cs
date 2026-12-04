using HimmelbarProjekt.DB;
using HimmelbarProjekt.Models;
using System.Data;


namespace HimmelbarProjekt.Repositories
{
    public class UserRepository
    {
        //Injector databaseFactory
        IDatabaseFactory databaseFactory;

        public UserRepository(IDatabaseFactory databaseFactory)
        {
            this.databaseFactory = databaseFactory;
        }

        //metode til at oprette en user
        public void CreateUser(UserModel user)
        {

            using IDbConnection connection = databaseFactory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

             
            command.CommandText = @"INSERT INTO User(Username, Password, FirstName, Surname, Role) Values (@Username, @Password, @FirstName, @Surname, @Role)";
            /*
            IDbDataParameter nameParameter = command.CreateParameter();
            nameParameter.ParameterName = "@Username";
            nameParameter.DbType = DbType.String;
            nameParameter.Value = user.Username;
            command.Parameters.Add(nameParameter);

            IDbDataParameter passwordParameter = command.CreateParameter();
            passwordParameter.ParameterName = "@Password";
            passwordParameter.DbType = DbType.String;
            passwordParameter.Value = user.Password;
            command.Parameters.Add(passwordParameter);

            IDbDataParameter firstNameParameter = command.CreateParameter();
            firstNameParameter.ParameterName = "@FirstName";
            firstNameParameter.DbType = DbType.String;
            firstNameParameter.Value = user.FirstName;
            command.Parameters.Add(firstNameParameter);

            IDbDataParameter surnameParameter = command.CreateParameter();
            surnameParameter.ParameterName = "@Surname";
            surnameParameter.DbType = DbType.String;
            surnameParameter.Value = user.Surname;
            command.Parameters.Add(surnameParameter);

            IDbDataParameter roleParameter = command.CreateParameter();
            roleParameter.ParameterName = "@Role";
            roleParameter.DbType = DbType.String;
            roleParameter.Value = user.Role;
            command.Parameters.Add(roleParameter);
            */

            command.ExecuteNonQuery();




        }


        //mtode til at hente alle users
        public List<UserModel> ReadAllUsers()
        {
            List<UserModel> users = new List<UserModel>();

            using IDbConnection connection = databaseFactory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM USER";

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("UserId"));
                string username = reader.GetString(reader.GetOrdinal("Username"));
                string password = reader.GetString(reader.GetOrdinal("Password"));
                string firstName = reader.GetString(reader.GetOrdinal("FirstName"));
                string surname = reader.GetString(reader.GetOrdinal("Surname"));
                string role = reader.GetString(reader.GetOrdinal("Role"));

                /*
                UserModel user = new UserModel();
                user.UserId = id;
                user.Username = username;
                user.Password = password;
                user.FirstName = firstName;
                user.Surname = surname;
                user.Role = role;
                
                users.Add(user);
                */
            }

            return users;
        }
    }
}
