using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class ItemService
    {
        IItemRepository itemRepository;
        IIngredientRepository ingredientRepository;
        public ItemService(IItemRepository itemRepository, IIngredientRepository ingredientRepository)
        {
            this.itemRepository = itemRepository;
            this.ingredientRepository = ingredientRepository;
        }

        public List<ItemModel> GetItemsByType(int itemType)
        {
            return itemRepository.GetAllItemsByType(itemType);
        }


        public List<ItemModel> GetItems()
        {
            return itemRepository.GetAllItems();
        }

        public bool HasRequiredIngredients(int itemId)
        {
            List<IngredientModel> ingredients = ingredientRepository.GetIngredientsForItem(itemId);

            //Returnerer true hvis alle elementer i lambda udtrykket "passer" tjekket - altså hvis alle elementers Amount property er over 0
            return ingredients.All(i => i.Amount > 0);
        }

        public bool CanOrder(ItemModel item)
        {
            //Hvis det er en drink
            if (item.Type == 0)
            {
                if (item.Amount > 0)
                {
                    return true;
                }

                return HasRequiredIngredients(item.ItemId);
            }

            // Alt andet en drinks
            return item.Amount > 0;
        }

        public void UpdateStorage(List<ItemModel> items)
        {
            foreach (var item in items)
            {
                //Henter Item fra database så vi er sikre på amount er up to date
                ItemModel storedItem = itemRepository.GetItemByItemId(item.ItemId);

                //Drinks har typen 0 og er den eneste med ingredienser
                if (storedItem.Type == 0)
                {
                    if (storedItem.Amount > 0)
                    {
                        itemRepository.SubtractItem(storedItem.ItemId);
                    }
                    else
                    {
                        if (HasRequiredIngredients(storedItem.ItemId) != true)
                        {
                            throw new Exception($"{storedItem.ItemName} kan ikke laves, da der mangler ingredienser.");
                        }

                        List<IngredientModel> ingredients = ingredientRepository.GetIngredientsForItem(storedItem.ItemId);

                        foreach (var ingredient in ingredients)
                        {
                            ingredientRepository.SubtractIngredient(ingredient.IngredientId);
                        }
                    }
                }

                //Alt der ikke er drinks
                else
                {
                    if (storedItem.Amount <= 0)
                    {
                        throw new Exception($"{storedItem.ItemName} er udsolgt.");
                    }

                    itemRepository.SubtractItem(storedItem.ItemId);
                }
            }
        }
    }
}
