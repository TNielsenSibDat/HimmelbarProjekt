using HimmelbarProjekt.Models;
using System.Data;

namespace HimmelbarProjekt.Interfaces
{
    public interface IItemRepository
    {
        public List<ItemModel> GetAllItemsByType(int itemType);
        

        public List<ItemModel> GetItemsForOrder(int orderId);
        
    }
}
