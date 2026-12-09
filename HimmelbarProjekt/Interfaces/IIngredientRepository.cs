using HimmelbarProjekt.DB;
using HimmelbarProjekt.Models;
using System.Data;

namespace HimmelbarProjekt.Interfaces
{
    public interface IIngredientRepository
    {
        public List<IngredientModel> GetIngredientsForItem(int itemId);

        public void SubtractIngredient(int IngredientId);

        public List<IngredientModel> GetAllIngredients();
    }
}
