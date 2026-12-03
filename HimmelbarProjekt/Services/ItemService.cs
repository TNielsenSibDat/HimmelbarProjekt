using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class ItemService
    {
        ItemRepository itemRepository;
        public ItemService(ItemRepository itemRepository)
        {
            this.itemRepository = itemRepository;
        }

        public List<ItemModel> GetItemsByType(int itemType)
        {
            return itemRepository.GetAllItemsByType(itemType);
        }

        public List<IngredientModel> GetIngredientsForItem(int itemId)
        {
            return itemRepository.GetIngredientsForItem(itemId);
        }

    }
}
