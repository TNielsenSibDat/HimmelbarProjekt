using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class IngredientService
    {
        public IIngredientRepository ingredientRepository;



        public IngredientService(IIngredientRepository ingredientRepository)
        {
            this.ingredientRepository = ingredientRepository;
        }

        public List<IngredientModel> GetIngredientByItem(int itemId)
        {
            return ingredientRepository.GetIngredientsForItem(itemId);
        }

        public List<IngredientModel> GetIngredients()
        {
            return ingredientRepository.GetAllIngredients();
        }
    }
}
