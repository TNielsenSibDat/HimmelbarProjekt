using HimmelbarProjekt.Models;

namespace HimmelbarProjekt.Interfaces
{
    public interface IOrderObserver
    {
        public void OrderCreated(OrderModel order);
    }
}
