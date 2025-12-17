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
        public Client Client { get; } //кому куда что
        public Courier Courier { get; set; } // для красоты(чтоб знали с кого спросить)
        public DeliveryStatus Status { get; set; }// не сделано делается сделано

        public Delivery(Order order, Client client)
        {
            Order = order;
            Client = client;
            Status = DeliveryStatus.NotStarted;// чето тут подумать насчет остального
        }
    }
}
