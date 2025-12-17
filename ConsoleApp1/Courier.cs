using System;

namespace LogisticsSystem
{
    class Courier
    {
        public int Id { get; }
        public string Name { get; }
        public Transport Transport { get; }
        public int CurrentCapacity { get; set; }
        public (double, double) Coordinates { get; private set; }
        public int WorkTime { get; private set; } // начальная 600.
        public Dictionary<Good, int> Bag { get; private set; } // сумка с товарами. пуста изначально.

        public Courier(int id, string name, Transport transport, (double, double) coordinates)
        {
            Id = id;
            Name = name;
            Transport = transport;
            Coordinates = coordinates; // доп начальное состояние. вынести в отдельную функцию в классе warehouse?
            WorkTime = 600;
            CurrentCapacity = transport.Capacity;
            Bag = new Dictionary<Good, int>();
        }

        public void Move((double, double) newCoordinates, int travelTime)
        {
            Coordinates = newCoordinates;
            WorkTime -= travelTime;
        }

        public void StoreGoods(Good good, int quantity)
        {
            if (Bag.ContainsKey(good))
                Bag[good] += quantity;
            else
                Bag[good] = quantity;
            CurrentCapacity -= good.Weight * quantity;
        }

        public void UnstoreGoods(Good good, int quantity)
        {
            if (Bag.ContainsKey(good))
            {
                Bag[good] -= quantity;
                if (Bag[good] <= 0)
                    Bag.Remove(good);
            }
            CurrentCapacity += good.Weight * quantity;
        }
    }
}
