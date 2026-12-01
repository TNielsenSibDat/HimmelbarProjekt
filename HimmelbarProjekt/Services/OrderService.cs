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


        //Metode til at hente alle orders (bruges til medarbejders ordreoversigt) sendes til repo


        //Metode til at hente alle orders baseret på gæsteid (bruges til gæsters historik) sendes til repo


        //Metode til at gemme order i databasen sendes til repo


        //Metode til at beregne totalpris af alle items i order



    }
}
