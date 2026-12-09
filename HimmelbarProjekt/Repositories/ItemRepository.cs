using HimmelbarProjekt.DB;
using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using Microsoft.Data.Sqlite;
using System.Data;

namespace HimmelbarProjekt.Repositories
{
    public class ItemRepository : IItemRepository
    {
        IDatabaseFactory factory;
        public ItemRepository(IDatabaseFactory factory)
        {
            this.factory = factory;
        }

       

        public List<ItemModel> GetAllItemsByType(int itemType)
        {
            List<ItemModel> itemList = new List<ItemModel>();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT ItemId, ItemName, Amount, Type, ItemPrice FROM Item WHERE Type = @Type";

            IDbDataParameter typeParameter = command.CreateParameter();
            typeParameter.ParameterName = "@Type";
            typeParameter.DbType = DbType.Int32;
            typeParameter.Value = itemType;
            command.Parameters.Add(typeParameter);

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ItemModel item = new ItemModel();

                // bruger reader til at hente oplysninger omkring bestemt item og gemmer dem i variabler
                int itemId = reader.GetInt32(reader.GetOrdinal("ItemId"));
                string itemName = reader.GetString(reader.GetOrdinal("ItemName"));
                int amount = reader.GetInt32(reader.GetOrdinal("Amount"));
                int type = reader.GetInt32(reader.GetOrdinal("Type"));
                decimal itemPrice = reader.GetDecimal(reader.GetOrdinal("ItemPrice"));

                // tildeler oplysninger om item til item objektets properties
                item.ItemId = itemId;
                item.ItemName = itemName;
                item.Amount = amount;
                item.Type = type;
                item.Price = itemPrice;

                itemList.Add(item);
            }

            return itemList;
        }

        public List<ItemModel> GetItemsForOrder(int orderId)
        {
            List<ItemModel> items = new List<ItemModel>();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT Item.* FROM Item INNER JOIN Contains ON Item.ItemId = Contains.Item_Id WHERE Contains.Order_Id = @OrderId";

            IDbDataParameter orderIdParameter = command.CreateParameter();
            orderIdParameter.ParameterName = "@OrderId";
            orderIdParameter.DbType = DbType.Int32;
            orderIdParameter.Value = orderId;
            command.Parameters.Add(orderIdParameter);

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ItemModel item = new ItemModel();

                int itemId = reader.GetInt32(reader.GetOrdinal("ItemId"));
                string itemName = reader.GetString(reader.GetOrdinal("ItemName"));
                int amount = reader.GetInt32(reader.GetOrdinal("Amount"));
                int type = reader.GetInt32(reader.GetOrdinal("Type"));
                decimal price = reader.GetDecimal(reader.GetOrdinal("ItemPrice"));

                item.ItemId = itemId;
                item.ItemName = itemName;
                item.Amount = amount;
                item.Type = type;
                item.Price = price;

                items.Add(item);
            }

            return items;
        }

        public void SubtractItem(int itemId)
        {
            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"UPDATE Item SET Amount = Amount - 1 WHERE ItemId = @ItemId AND Amount > 0";

            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = "@ItemId";
            parameter.Value = itemId;

            command.Parameters.Add(parameter);

            command.ExecuteNonQuery();
        }


        public ItemModel GetItemByItemId(int itemId)
        {
            ItemModel item = new();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT ItemId, ItemName, Amount, Type, ItemPrice FROM Item WHERE ItemId = @ItemId";

            IDbDataParameter parameter = command.CreateParameter();

            parameter.ParameterName = "@ItemId";
            parameter.Value = itemId;

            command.Parameters.Add(parameter);

            using IDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                item.ItemId = reader.GetInt32(0);
                item.ItemName = reader.GetString(1);
                item.Amount = reader.GetInt32(2);
                item.Type = reader.GetInt32(3);
                item.Price = reader.GetDecimal(4);
            }

            return item;
        }

        public List<ItemModel> GetAllItems()
        {
            List<ItemModel> items = new();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM Item";

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ItemModel item = new();

                item.ItemId = reader.GetInt32(reader.GetOrdinal("ItemId"));
                item.ItemName = reader.GetString(reader.GetOrdinal("ItemName"));
                item.Amount = reader.GetInt32(reader.GetOrdinal("Amount"));
                item.Type = reader.GetInt32(reader.GetOrdinal("Type"));
                item.Price = reader.GetDecimal(reader.GetOrdinal("ItemPrice"));

                items.Add(item);
            }

            return items;
        }
    }

}