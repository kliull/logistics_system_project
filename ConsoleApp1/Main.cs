using System;

namespace LogisticsSystem
{
    class App
    {
        static void Main(string[] args)
        {
            if (args.Length == 0) return;

            string path = args[0];
            IFileReader reader = new CSVFileAdapter();
            IDeliveryStrategy strategy = new NaiveDeliveryStrategy();

            var goods = DataLoader.LoadGoods(path, reader);
            var warehouses = DataLoader.LoadWarehouses(path, reader, goods);
            var couriers = DataLoader.LoadCouriers(path, reader);
            var orders = DataLoader.LoadOrders(path, reader, goods);
            var deliveries = DataLoader.LoadDeliveries(path, reader, orders);

            strategy.DeliveryAssign(couriers, deliveries, warehouses);

            DeliveryWriter.Save(path, deliveries);
            PlanWriter.Save(path, couriers);
        }
    }
}
