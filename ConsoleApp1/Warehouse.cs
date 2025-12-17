using System;

namespace LogisticsSystem
{
    class Warehouse
    {
        public int Id { get; }
        public string Name { get; }
        public (double, double) Coordinates { get; }
        public Dictionary<string, int> RemainingGoods { get; }
        public int AssemblyTime { get; }

        public Warehouse(
            int id,
            string name,
            (double, double) coordinates,
            Dictionary<string, int> remainingGoods,
            int assemblyTime
        )
        {
            Id = id;
            Name = name;
            Coordinates = coordinates;
            RemainingGoods = remainingGoods;
            AssemblyTime = assemblyTime;
        }
    }
}
