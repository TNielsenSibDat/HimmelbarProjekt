using HimmelbarProjekt.DB;
using HimmelbarProjekt.Models;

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

        public List<string> GetAllItemNamesByType(int itemType)
        {



            return null;
        }

    }
}
