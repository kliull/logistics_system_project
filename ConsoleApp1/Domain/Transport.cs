using System;

namespace LogisticsSystem
{
    abstract class Transport
    {
        public abstract string Name { get; }
        public abstract int Capacity { get; }
        public abstract int Speed { get; }

        public int Time((double, double) warehouseCoordinates, (double, double) clientCoordinates)
        {
            double Distance =
                Math.Abs(warehouseCoordinates.Item1 - clientCoordinates.Item1)
                + Math.Abs(warehouseCoordinates.Item2 - clientCoordinates.Item2);
            return (int)(Distance / Speed);
        }
    }

    class TransportFactory
    {
        public static Transport Create(string type)
        {
            return type switch
            {
                "Car" => new CarTransport(),
                "Bike" => new BikeTransport(),
                "Human" => new HumanTransport(),
                _ => throw new NotImplementedException(),
            };
        }
    }

    class CarTransport : Transport
    {
        public override string Name => "Car";
        public override int Capacity => 400;
        public override int Speed => 60;
    }

    class BikeTransport : Transport
    {
        public override string Name => "Bike";
        public override int Capacity => 150;
        public override int Speed => 20;
    }

    class HumanTransport : Transport
    {
        public override string Name => "Human";
        public override int Capacity => 100;
        public override int Speed => 8;
    }
}
