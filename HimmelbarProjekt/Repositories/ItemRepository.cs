using HimmelbarProjekt.DB;
using HimmelbarProjekt.Models;
using Microsoft.Data.Sqlite;
using System.Data;

namespace HimmelbarProjekt.Repositories
{
    public class ItemRepository
    {
        IDatabaseFactory factory;
        public ItemRepository(IDatabaseFactory factory)
        {
            this.factory = factory;
        }

        public List<IngredientModel> GetIngredients(string itemName)
        {
            return null;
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

    }
}
