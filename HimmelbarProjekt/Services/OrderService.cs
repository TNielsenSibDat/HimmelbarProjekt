using HimmelbarProjekt.Models;
using HimmelbarProjekt.Repositories;

namespace HimmelbarProjekt.Services
{
    public class OrderService
    {
        public OrderRepository orderRepository;
        


        public OrderService(OrderRepository orderRepository)
        {
            this.orderRepository = orderRepository;
        }

        public void AddOrder(int userId, int tableId, List<ItemModel> items)
        {
            int orderId = orderRepository.CreateOrder(userId, tableId);
            
            AddItemsInOrder(orderId, items);

            
        }

        public void AddItemsInOrder(int orderId, List<ItemModel> items)
        {
            orderRepository.AddItemsToOrder(orderId, items);
        }

        //Metode til at hente alle orders (bruges til medarbejders ordreoversigt) sendes til repo


        //Metode til at hente alle orders baseret på gæsteid (bruges til gæsters historik) sendes til repo


        //Metode til at gemme order i databasen sendes til repo


        //Metode til at beregne totalpris af alle items i order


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
