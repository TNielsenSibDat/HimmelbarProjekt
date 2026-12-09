using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class OrderService
    {
        IOrderRepository orderRepository;
        IItemRepository itemRepository;
        IIngredientRepository ingredientRepository;

        OrderNotification notifier;

        public OrderService(IOrderRepository orderRepository, IItemRepository itemRepository, IIngredientRepository ingredientRepository, OrderNotification notifier)
        {
            this.orderRepository = orderRepository;
            this.itemRepository = itemRepository;
            this.ingredientRepository = ingredientRepository;
            this.notifier = notifier;
        }

        public void AddOrder(int userId, int tableId, List<ItemModel> items)
        {
            UpdateStorage(items);
            
            int orderId = orderRepository.CreateOrder(userId, tableId);
            
            AddItemsInOrder(orderId, items);


            OrderModel order = orderRepository.GetOrderByOrderId(orderId);

            if (order != null)
            {
                order.items = items;
                notifier.NotifyObservers(order);
            }


        }

        public void AddItemsInOrder(int orderId, List<ItemModel> items)
        {
            orderRepository.AddItemsToOrder(orderId, items);
        }

        //Metode til at hente alle orders (bruges til medarbejders ordreoversigt) sendes til repo


        //Metode til at hente alle orders baseret på gæsteid (bruges til gæsters historik) sendes til repo
        public List<OrderModel> GetOrdersByUserId(int userId)
        {
            List<OrderModel> orders = orderRepository.GetOrdersByUserId(userId);

            foreach (var order in orders)
            {
                order.items = itemRepository.GetItemsForOrder(order.orderId);

                foreach (var item in order.items)
                {
                    item.Ingredients = ingredientRepository.GetIngredientsForItem(item.ItemId);
                }
            }

            return orders;
        }

        public List<OrderModel> GetOrders()
        {

            List<OrderModel> orders = orderRepository.GetAllOrders();

            foreach (var order in orders)
            {
                order.items = itemRepository.GetItemsForOrder(order.orderId);

                foreach (var item in order.items)
                {
                    item.Ingredients = ingredientRepository.GetIngredientsForItem(item.ItemId);
                }
            }

            return orders;
        }

        public void UpdateStatusForOrder(int orderId, string status)
        {
            var order = orderRepository.GetOrderByOrderId(orderId);

            if (order != null)
            {
                order.status = status;

                orderRepository.UpdateOrder(order);
            }
        }

        public void Subscribe(IOrderObserver observer)
        {
            notifier.Subscribe(observer);
        }

        public void UnSubscribe(IOrderObserver observer)
        {
            notifier.UnSubscribe(observer);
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



        //Metode til at tilføje en vare til ordre
        //(rent visuelt svarer det vel til at navnet på varen skrives i ordre-vinduet
        //- det navn tager vores program så og "søger" efter i databasen
        //- hvis det fx er mojito hentes alle ingredienser for mojito
        //- så skal der vises måske checkboxe ud fra hver ingrediens hvor man så kan trykke nej til det man vil)
        //Skal vi så måske have en DrinkService klasse der står for den der søgningsmetode? Den står for at via et
        //string itemName at finde ud af hvilke ingredienser der indgår i den.


        //Metode ti at fjerne en vare fra ordre


        //Metode til at 


    }
}
