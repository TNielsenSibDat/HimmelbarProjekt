using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class IngredientService
    {
        public IngredientRepository ingredientRepository;



        public IngredientService(IngredientRepository ingredientRepository)
        {
            this.ingredientRepository = ingredientRepository;
        }

        public List<IngredientModel> GetIngredientByItem(int itemId)
        {
            return ingredientRepository.GetIngredientsForItem(itemId);
        }
    }
}
