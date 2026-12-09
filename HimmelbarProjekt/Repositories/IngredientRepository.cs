using HimmelbarProjekt.DB;
using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using System.Data;

namespace HimmelbarProjekt.Repositories
{
    public class IngredientRepository: IIngredientRepository
    {

        IDatabaseFactory factory;
        public IngredientRepository(IDatabaseFactory factory)
        {
            this.factory = factory;
        }



        //CHUNGUS
        public List<IngredientModel> GetIngredientsForItem(int itemId)
        {
            List<IngredientModel> ingredients = new List<IngredientModel>();

            using IDbConnection connection = factory.CreateConnection();

            connection.Open();

            using IDbCommand command = connection.CreateCommand();

            command.CommandText = @"SELECT Ingredient.* FROM Ingredient INNER JOIN MadeOf ON Ingredient.IngredientId = MadeOf.Ingredient_Id WHERE MadeOf.Item_Id = @ItemId";

            IDbDataParameter itemIdParameter = command.CreateParameter();
            itemIdParameter.ParameterName = "@ItemId";
            itemIdParameter.DbType = DbType.Int32;
            itemIdParameter.Value = itemId;
            command.Parameters.Add(itemIdParameter);

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                IngredientModel ingredient = new IngredientModel();

                // bruger reader til at hente oplysninger omkring bestemt ingredient
                int ingredientId = reader.GetInt32(reader.GetOrdinal("IngredientId"));
                string ingredientName = reader.GetString(reader.GetOrdinal("IngredientName"));
                int amount = reader.GetInt32(reader.GetOrdinal("Amount"));

                // tildeler oplysninger til ingredient objektet
                ingredient.IngredientId = ingredientId;
                ingredient.IngredientName = ingredientName;
                ingredient.Amount = amount;

                ingredients.Add(ingredient);
            }

            return ingredients;

        }
    }
}
