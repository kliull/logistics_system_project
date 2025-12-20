using System;

namespace LogisticsSystem
{
    class Courier
    {
        public int Id { get; }
        public string Name { get; }
        public Transport Transport { get; }
        public int CurrentCapacity { get; set; }
        public (double, double) Coordinates { get; set; }
        public int WorkTime { get; set; }
        public Dictionary<Good, int> Bag { get; private set; }
        public List<RouteStep> Plan { get; } = new List<RouteStep>();

        public Courier(int id, string name, Transport transport, (double, double) coordinates)
        {
            Id = id;
            Name = name;
            Transport = transport;
            Coordinates = coordinates;
            WorkTime = 600;
            CurrentCapacity = transport.Capacity;
            Bag = new Dictionary<Good, int>();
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
