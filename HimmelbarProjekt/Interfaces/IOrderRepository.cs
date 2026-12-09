using HimmelbarProjekt.Models;
using System.Data;

namespace HimmelbarProjekt.Interfaces
{
    public interface IOrderRepository
    {
        public int CreateOrder(int userId, int tableId);
        

        public void AddItemsToOrder(int orderId, List<ItemModel> items);
        

        public List<OrderModel> GetOrdersByUserId(int userId);

        public List<OrderModel> GetAllOrders();

        public OrderModel GetOrderByOrderId(int orderId);

        public void UpdateOrder(OrderModel order);


    }
}
