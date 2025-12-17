using System;

namespace LogisticsSystem
{
    class Client
    {
        public string Name { get; }
        public (double, double) Coordinates { get; }

        public Client(string name, (double, double) coordinates)
        {
            Name = name;
            Coordinates = coordinates;
        }
    }
}
