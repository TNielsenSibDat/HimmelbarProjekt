using HimmelbarProjekt.DB;
using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using HimmelbarProjekt.Services;
using System.Data;

namespace HimmelbarProjekt.Repositories
{
    public class OrderRepository : IOrderRepository
    {


        IDatabaseFactory factory;
      
        public OrderRepository(IDatabaseFactory factory)
        {
            this.factory = factory;
            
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
            statusParameter.Value = "Afventer";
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


        public List<OrderModel> GetAllOrders()
        {
            List<OrderModel> orders = new List<OrderModel>();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT * FROM ""Order""";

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

        public OrderModel GetOrderByOrderId(int orderId)
        {
            OrderModel order = new OrderModel();
            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT OrderId, Status, TableId, User_Id FROM ""Order"" WHERE OrderId = @OrderId";

            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = "@OrderId";
            parameter.Value = orderId;

            command.Parameters.Add(parameter);

            using IDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {

                int retrievedOrderId = reader.GetInt32(reader.GetOrdinal("OrderId"));
                string status = reader.GetString(reader.GetOrdinal("Status"));
                int tableId = reader.GetInt32(reader.GetOrdinal("TableId"));
                int retrievedUserId = reader.GetInt32(reader.GetOrdinal("User_Id"));

                order.orderId = retrievedOrderId;
                order.status = status;
                order.tableId = tableId;
                order.userId = retrievedUserId;

                
            }

            return order;
        }


        public void UpdateOrder(OrderModel order)
        {
            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"UPDATE ""Order"" SET Status = @Status, TableId = @TableId, User_Id = @UserId WHERE OrderId = @OrderId";

            IDbDataParameter statusParameter = command.CreateParameter();
            statusParameter.ParameterName = "@Status";
            statusParameter.Value = order.status;
            command.Parameters.Add(statusParameter);

            IDbDataParameter tableParameter = command.CreateParameter();
            tableParameter.ParameterName = "@TableId";
            tableParameter.Value = order.tableId;
            command.Parameters.Add(tableParameter);

            IDbDataParameter userParameter = command.CreateParameter();
            userParameter.ParameterName = "@UserId";
            userParameter.Value = order.userId;
            command.Parameters.Add(userParameter);

            IDbDataParameter orderIdParameter = command.CreateParameter();
            orderIdParameter.ParameterName = "@OrderId";
            orderIdParameter.Value = order.orderId;
            command.Parameters.Add(orderIdParameter);

            command.ExecuteNonQuery();
        }
    }
}
