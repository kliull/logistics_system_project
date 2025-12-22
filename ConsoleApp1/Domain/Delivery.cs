using System;

namespace LogisticsSystem
{
    class Delivery
    {
        public Order Order { get; }
        public Client Client { get; }
        public Courier Courier { get; set; }

        public Delivery(Order order, Client client)
        {
            Order = order;
            Client = client;
        }
    }
}
