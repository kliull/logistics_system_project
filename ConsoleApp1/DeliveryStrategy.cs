using System;

namespace LogisticsSystem
{
    interface IDeliveryStrategy
    {
        void DeliveryAssign(
            List<Courier> couriers,
            List<Delivery> deliveries,
            List<Warehouse> warehouses
        );
    }

    class NaiveDeliveryStrategy : IDeliveryStrategy
    {
        public void DeliveryAssign(
            List<Courier> couriers,
            List<Delivery> deliveries,
            List<Warehouse> warehouses
        )
        {
            foreach (var delivery in deliveries)
            {
                var courier = FindCourierForDelivery(couriers, delivery);
                if (courier == null)
                    continue;

                var pickupPlan = ChoosePickupRoute(courier, delivery.Order, warehouses);
                if (pickupPlan == null)
                    continue;

                int totalTime = CalculateTotalTime(courier, delivery.Client, pickupPlan);
                if (totalTime > courier.WorkTime)
                    continue;

                ApplyPlanToCourier(courier, pickupPlan, delivery, totalTime);

                delivery.Courier = courier;
                delivery.Status = DeliveryStatus.InProgress;
            }
        }

        private Courier FindCourierForDelivery(List<Courier> couriers, Delivery delivery)
        {
            foreach (var courier in couriers)
            {
                if (CheckCourier.CheckCourierCapacity(courier, delivery.Order))
                    return courier;
            }
            return null;
        }

        private List<(Warehouse warehouse, Dictionary<Good, int> goods)> ChoosePickupRoute(
            Courier courier,
            Order order,
            List<Warehouse> warehouses
        )
        {
            var needed = new Dictionary<Good, int>(order.GoodsList);
            var plan = new List<(Warehouse, Dictionary<Good, int>)>();

            while (needed.Count > 0)
            {
                Warehouse wh = FindNearestWarehouse(courier, warehouses);
                if (wh == null)
                    return null;
                var taken = TakeGoodsFromWarehouse(wh, needed);
                plan.Add((wh, taken));
            }
            return plan;
        }

        private Warehouse FindNearestWarehouse(Courier courier, List<Warehouse> warehouses)
        {
            (double, Warehouse) minDistanceWarehouse = (1000000000, null);
            foreach (var warehouse in warehouses)
            {
                double distance =
                    Math.Abs(warehouse.Coordinates.Item1 - courier.Coordinates.Item1)
                    + Math.Abs(warehouse.Coordinates.Item2 - courier.Coordinates.Item2);
                if (distance < minDistanceWarehouse.Item1)
                {
                    minDistanceWarehouse.Item1 = distance;
                    minDistanceWarehouse.Item2 = warehouse;
                }
            }
            return minDistanceWarehouse.Item2;
        }

        private Dictionary<Good, int> TakeGoodsFromWarehouse(
            Warehouse warehouse,
            Dictionary<Good, int> needed
        )
        {
            var taken = new Dictionary<Good, int>();
            foreach (var good in needed)
            {
                int take = Math.Min(warehouse.RemainingGoods[good.Key], good.Value);
                taken[good.Key] = take;
                if (warehouse.RemainingGoods.ContainsKey(good.Key))
                    warehouse.RemoveGoods(good.Key, take);
                needed[good.Key] -= take;
                if (needed[good.Key] == 0)
                    needed.Remove(good.Key);
            }
            return taken;
        }

        int CalculateTotalTime(
            Courier courier,
            Client client,
            List<(Warehouse warehouse, Dictionary<Good, int> goods)> pickupPlan
        )
        {
            int totalTime = 0;
            foreach ((Warehouse, Dictionary<Good, int>) stop in pickupPlan)
            {
                Warehouse warehouse = stop.Item1;
                totalTime += courier.Transport.Time(warehouse.Coordinates, courier.Coordinates);
                totalTime += warehouse.AssemblyTime;
            }
            totalTime += courier.Transport.Time(courier.Coordinates, client.Coordinates);
            return totalTime;
        }

        void ApplyPlanToCourier(
            Courier courier,
            List<(Warehouse, Dictionary<Good, int>)> pickupPlan,
            Delivery delivery,
            int totalTime
        )
        {
            int currentTime = 0;

            foreach (var (warehouse, goods) in pickupPlan)
            {
                foreach (var (good, quantity) in goods)
                {
                    courier.StoreGoods(good, quantity);

                    courier.Plan.Add(
                        new RouteStep(
                            timeMinutes: currentTime,
                            locationName: warehouse.Name,
                            coordinates: warehouse.Coordinates,
                            action: "забрать",
                            good: good,
                            quantity: quantity
                        )
                    );

                    currentTime += warehouse.AssemblyTime;
                }
            }

            foreach (var (good, quantity) in delivery.Order.GoodsList)
            {
                courier.Plan.Add(
                    new RouteStep(
                        timeMinutes: currentTime,
                        locationName: delivery.Client.Name,
                        coordinates: delivery.Client.Coordinates,
                        action: "отдать",
                        good: good,
                        quantity: quantity
                    )
                );
            }

            courier.WorkTime -= totalTime;
            courier.Coordinates = delivery.Client.Coordinates;
        }
    }
}
