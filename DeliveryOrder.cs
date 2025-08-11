using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern2_Piece_jointe_D.Z_18._07._25
{
    public class DeliveryOrder
    {
        private readonly List<IDeliveryObserver> observers = new List<IDeliveryObserver>();
        private string status;
        public string OrderName { get; }

        public DeliveryOrder(string orderName)
        {
            OrderName = orderName;
        }

        public string Status
        {
            get => status;
            set
            {
                status = value;
                NotifyObservers();
            }
        }

        public void AddObserver(IDeliveryObserver observer)
        {
            observers.Add(observer);
        }

        public void RemoveObserver(IDeliveryObserver observer)
        {
            observers.Remove(observer);
        }

        private void NotifyObservers()
        {
            foreach (var observer in observers)
            {
                observer.Update($"{OrderName} is now {status}");
            }
        }
    }
}
