namespace LogisticsSystem
{
    class RouteStep
    {
        public int TimeMinutes { get; }
        public string LocationName { get; }
        public (double, double) Coordinates { get; }
        public string Action { get; }
        public Good Good { get; }
        public int Quantity { get; }

        public RouteStep(
            int timeMinutes,
            string locationName,
            (double, double) coordinates,
            string action,
            Good good,
            int quantity
        )
        {
            TimeMinutes = timeMinutes;
            LocationName = locationName;
            Coordinates = coordinates;
            Action = action;
            Good = good;
            Quantity = quantity;
        }

        public string Format()
        {
            int h = 10 + (TimeMinutes / 60);
            int m = TimeMinutes % 60;

            string time = $"{h:D2}:{m:D2}";
            return $"{time} \"{LocationName} ({Coordinates.Item1}, {Coordinates.Item2})\" {Action} {Quantity} \"{Good.Name} ({Good.Weight})\"";
        }
    }
}
