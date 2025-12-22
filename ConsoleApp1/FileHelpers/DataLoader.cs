using System;

namespace LogisticsSystem
{
    static class DataLoader
    {
        public static List<Good> LoadGoods(string folder, IFileReader reader)
        {
            var strings = reader.Read(Path.Combine(folder, "goods.csv"));
            var goods = new List<Good>();
            foreach (var string1 in strings)
            {
                int id = int.Parse(string1[0]);
                string name = string1[1];
                int weight = int.Parse(string1[2]);
                goods.Add(new Good(id, name, weight));
            }

            return goods;
        }

        public static List<Warehouse> LoadWarehouses(
            string folder,
            IFileReader reader,
            List<Good> goods
        )
        {
            var warehouses = new List<Warehouse>();
            var warehouseStrings = reader.Read(Path.Combine(folder, "warehouses.csv"));
            foreach (var string1 in warehouseStrings)
            {
                int id = int.Parse(string1[0]);
                string name = string1[1];
                double x = double.Parse(string1[2]);
                double y = double.Parse(string1[3]);
                int assembly = int.Parse(string1[4]);
                warehouses.Add(
                    new Warehouse(id, name, (x, y), new Dictionary<Good, int>(), assembly)
                );
            }

            var stockRows = reader.Read(Path.Combine(folder, "warehouses_goods.csv"));
            foreach (var r in stockRows)
            {
                int whId = int.Parse(r[0]);
                int goodId = int.Parse(r[1]);
                int qty = int.Parse(r[2]);

                var wh = warehouses.First(w => w.Id == whId);
                var good = goods.First(g => g.Id == goodId);

                if (!wh.RemainingGoods.ContainsKey(good))
                    wh.RemainingGoods[good] = 0;

                wh.RemainingGoods[good] += qty;
            }

            return warehouses;
        }

        public static List<Courier> LoadCouriers(string folder, IFileReader reader)
        {
            var strings = reader.Read(Path.Combine(folder, "couriers.csv"));
            var couriers = new List<Courier>();
            foreach (var string1 in strings)
            {
                int id = int.Parse(string1[0]);
                string name = string1[1];
                string transportType = string1[2];
                double x = double.Parse(string1[3]);
                double y = double.Parse(string1[4]);
                Transport transport = TransportFactory.Create(transportType);
                couriers.Add(new Courier(id, name, transport, (x, y)));
            }

            return couriers;
        }

        public static List<Order> LoadOrders(string folder, IFileReader reader, List<Good> goods)
        {
            var strings = reader.Read(Path.Combine(folder, "orders.csv"));
            var orders = new Dictionary<int, Order>();

            foreach (var string1 in strings)
            {
                int orderId = int.Parse(string1[0]);
                int goodId = int.Parse(string1[1]);
                int quantity = int.Parse(string1[2]);

                if (!orders.ContainsKey(orderId))
                    orders[orderId] = new Order(orderId, new Dictionary<Good, int>());
                var good = goods.First(g => g.Id == goodId);

                if (!orders[orderId].GoodsList.ContainsKey(good))
                    orders[orderId].GoodsList[good] = 0;
                orders[orderId].GoodsList[good] += quantity;
            }

            return orders.Values.ToList();
        }

        public static List<Delivery> LoadDeliveries(
            string folder,
            IFileReader reader,
            List<Order> orders
        )
        {
            var strings = reader.Read(Path.Combine(folder, "deliveries.csv"));
            var deliveries = new List<Delivery>();
            var ordersById = orders.ToDictionary(o => o.Id);

            foreach (var string1 in strings)
            {
                int orderId = int.Parse(string1[0]);
                string clientName = string1[1];
                double x = double.Parse(string1[2]);
                double y = double.Parse(string1[3]);

                var client = new Client(clientName, (x, y));
                deliveries.Add(new Delivery(ordersById[orderId], client));
            }

            return deliveries;
        }
    }
}
