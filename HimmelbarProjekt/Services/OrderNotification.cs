using HimmelbarProjekt.Interfaces;
using HimmelbarProjekt.Models;

namespace HimmelbarProjekt.Services
{
    public class OrderNotification
    {
        private readonly List<IOrderObserver> observers = new();

        public void Subscribe(IOrderObserver observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void UnSubscribe(IOrderObserver observer)
        {
            observers.Remove(observer);
        }

        public void NotifyObservers(OrderModel order)
        {
            foreach (var observer in observers)
            {
                observer.OrderCreated(order);
            }
        }
    }
}
