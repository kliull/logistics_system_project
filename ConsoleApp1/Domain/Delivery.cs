using System;

namespace LogisticsSystem
{
    enum DeliveryStatus
    {
        NotStarted,
        InProgress,
        Completed,
    }

    class Delivery
    {
        public Order Order { get; }
        public Client Client { get; }
        public Courier Courier { get; set; }
        public DeliveryStatus Status { get; set; }

        public Delivery(Order order, Client client)
        {
            Order = order;
            Client = client;
            Status = DeliveryStatus.NotStarted;
        }
    }
}
