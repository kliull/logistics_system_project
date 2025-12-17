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
            foreach (Delivery delivery in deliveries)
            {
                foreach (Courier courier in couriers)
                {
                    if (
                        CheckCourier.CheckCourierCapacity(courier, delivery.Order)
                        && CheckCourier.CheckCourierWorkTime(courier, delivery.Order)
                    )
                    {
                        delivery.Courier = courier;
                        delivery.Status = DeliveryStatus.InProgress;
                        // изменить для курьера
                        break;
                    }
                }
            }
        }
    }
}
