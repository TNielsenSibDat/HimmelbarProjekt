using HimmelbarProjekt.Models;
using System.Data;

namespace HimmelbarProjekt.Interfaces
{
    public interface IItemRepository
    {
        public List<ItemModel> GetAllItemsByType(int itemType);
        

        public List<ItemModel> GetItemsForOrder(int orderId);


        public void SubtractItem(int itemId);
        
        public ItemModel GetItemByItemId(int itemId);

        public List<ItemModel> GetAllItems();
    }
}
