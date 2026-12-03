using HimmelbarProjekt.Models;

namespace HimmelbarProjekt.Services
{
    public class CartService
    {
        public List<ItemModel> Items { get; } = new();

        public void AddItem(ItemModel item)
        {
            Items.Add(item);
        }

        public void RemoveItem(ItemModel item)
        {
            Items.Remove(item);
        }

        public void Clear()
        {
            Items.Clear();
        }
    }
}
