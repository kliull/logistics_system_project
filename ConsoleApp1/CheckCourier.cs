using System;

namespace LogisticsSystem
{
    class CheckCourier
    {
        public static int CountCapacity(Order order)
        {
            int totalWeight = 0;
            foreach (KeyValuePair<Good, int> good in order.GoodsList)
            {
                totalWeight += good.Value * good.Key.Weight;
            }
            return totalWeight;
        }

        public static bool CheckCourierCapacity(Courier courier, Order order)
        {
            if (courier.CurrentCapacity >= CountCapacity(order))
            {
                return true;
            }
            return false;
        }
    }
}
