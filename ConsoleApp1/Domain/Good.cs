using System;

namespace LogisticsSystem
{
    class Good
    {
        public int Id { get; }
        public string Name { get; }
        public int Weight { get; }

        public Good(int id, string name, int weight)
        {
            Id = id;
            Name = name;
            Weight = weight;
        }
    }
}
