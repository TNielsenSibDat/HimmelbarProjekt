using HimmelbarProjekt.DB;
using HimmelbarProjekt.Models;
using HimmelbarProjekt.Services;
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
        public int CreateOrder(int userId, int tableId)
        {
            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText =@"INSERT INTO ""Order"" (Status, TableId, User_Id) VALUES (@Status, @TableId, @UserId)";

            IDbDataParameter statusParameter = command.CreateParameter();
            statusParameter.ParameterName = "@Status";
            statusParameter.Value = "Pending";
            command.Parameters.Add(statusParameter);

            IDbDataParameter tableParameter = command.CreateParameter();
            tableParameter.ParameterName = "@TableId";
            tableParameter.Value = tableId;
            command.Parameters.Add(tableParameter);

            IDbDataParameter userParameter = command.CreateParameter();
            userParameter.ParameterName = "@UserId";
            userParameter.Value = userId;
            command.Parameters.Add(userParameter);

            command.ExecuteNonQuery();

            command.Parameters.Clear();

            //sql command til at hente id'et på sidst indsatte row
            command.CommandText = "SELECT last_insert_rowid()";

            //kører command og returnerer id'et som int
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void AddItemsToOrder(int orderId, List<ItemModel> items)
        {
            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            foreach (var item in items)
            {
                using IDbCommand command = connection.CreateCommand();

                command.CommandText = @"INSERT INTO Contains (Order_Id, Item_Id) VALUES (@OrderId, @ItemId)";

                IDbDataParameter orderIdParameter = command.CreateParameter();
                orderIdParameter.ParameterName = "@OrderId";
                orderIdParameter.Value = orderId;
                command.Parameters.Add(orderIdParameter);

                IDbDataParameter itemIdParameter = command.CreateParameter();
                itemIdParameter.ParameterName = "@ItemId";
                itemIdParameter.Value = item.ItemId;
                command.Parameters.Add(itemIdParameter);

                command.ExecuteNonQuery();
            }
        }

        public List<OrderModel> GetOrdersByUserId(int userId)
        {
            List<OrderModel> orders = new List<OrderModel>();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT OrderId, Status, TableId, User_Id FROM ""Order"" WHERE User_Id = @UserId";

            IDbDataParameter userIdParameter = command.CreateParameter();
            userIdParameter.ParameterName = "@UserId";
            userIdParameter.DbType = DbType.Int32;
            userIdParameter.Value = userId;
            command.Parameters.Add(userIdParameter);

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                OrderModel order = new OrderModel();

                int orderId = reader.GetInt32(reader.GetOrdinal("OrderId"));
                string status = reader.GetString(reader.GetOrdinal("Status"));
                int tableId = reader.GetInt32(reader.GetOrdinal("TableId"));
                int retrievedUserId = reader.GetInt32(reader.GetOrdinal("User_Id"));

                order.orderId = orderId;
                order.status = status;
                order.tableId = tableId;
                order.userId = retrievedUserId;

                orders.Add(order);
            }

            return orders;
        }
    }
}
