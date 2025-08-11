using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern2_Piece_jointe_D.Z_18._07._25
{
    public class Customer : IDeliveryObserver
    {
        private string name;

        public Customer(string name)
        {
            this.name = name;
        }

        public void Update(string status)
        {
            Console.WriteLine($"{name} notified: {status}");
        }
    }
}
