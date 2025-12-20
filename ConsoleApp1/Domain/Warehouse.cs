using System;

namespace LogisticsSystem
{
    class Warehouse
    {
        public int Id { get; }
        public string Name { get; }
        public (double, double) Coordinates { get; }
        public Dictionary<Good, int> RemainingGoods { get; }
        public int AssemblyTime { get; }

        public Warehouse(
            int id,
            string name,
            (double, double) coordinates,
            Dictionary<Good, int> remainingGoods,
            int assemblyTime
        )
        {
            Id = id;
            Name = name;
            Coordinates = coordinates;
            RemainingGoods = remainingGoods;
            AssemblyTime = assemblyTime;
        }

        public void RemoveGoods(Good good, int quantity)
        {
            RemainingGoods[good] -= quantity;
            if (RemainingGoods[good] == 0)
                RemainingGoods.Remove(good);
        }

        public int CountGoodStore(Good good)
        {
            if (RemainingGoods.ContainsKey(good))
                return RemainingGoods[good];
            else
                return 0;
        }
    }
}
