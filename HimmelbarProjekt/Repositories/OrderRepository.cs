using HimmelbarProjekt.DB;
using System.Data;

namespace HimmelbarProjekt.Repositories
{
    public class OrderRepository
    {

        IDatabaseFactory factory;
        public OrderRepository(IDatabaseFactory factory)
        {
            this.factory = factory;
        }

        //Test
        public List<int> Test()
        {
            List<int> userids = new List<int>();
            //Opretter connection og command
            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM USER";

            using IDataReader reader = command.ExecuteReader();
            userids.Add(1);
            //Så længe der er rows at læse
            while (reader.Read())
            {
                //bruger reader til at læse oplysninger om useren og gemmer dem i variabler
                int id = reader.GetInt32(reader.GetOrdinal("UserId"));
                

                

                //tilføjer user til listen
                userids.Add(id);
            }

            return userids;

        }

        //Metode til at hente alle orders (bruges til medarbejders ordreoversigt)


        //Metode til at hente alle orders baseret på gæsteid (bruges til gæsters historik)


        //Metode til at gemme order i databasen



    }
}
