using System;

namespace LogisticsSystem
{
    static class DeliveryWriter
    {
        public static void Save(string folder, List<Delivery> deliveries)
        {
            string path = Path.Combine(folder, "deliveries.csv");
            var lines = new List<string> { "order_id,client_name,client_x,client_y,courier_id" };
            foreach (var delivery in deliveries)
            {
                lines.Add(
                    $"{delivery.Order.Id},{delivery.Client.Name},{delivery.Client.Coordinates.Item1},{delivery.Client.Coordinates.Item2},{delivery.Courier.Id}"
                );
            }

            File.WriteAllLines(path, lines);
        }
    }
}
