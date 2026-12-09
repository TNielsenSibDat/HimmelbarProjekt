using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class ItemService
    {
        IItemRepository itemRepository;
        public ItemService(IItemRepository itemRepository)
        {
            this.itemRepository = itemRepository;
        }

        public List<ItemModel> GetItemsByType(int itemType)
        {
            return itemRepository.GetAllItemsByType(itemType);
        }


        public List<ItemModel> GetItems()
        {
            return itemRepository.GetAllItems();
        }

    }
}
