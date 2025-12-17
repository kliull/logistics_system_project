using System;

namespace LogisticsSystem
{
    class CheckCourier
    {
        public static bool CheckCourierWorkTime(Courier courier, Order order)
        {
            // осуществляем выбор склада, чекаем время. через рандом? тупо как то
            //
            return false;
        }
        public static bool CheckCourierCapacity(Courier courier, Order order)
        {
            int totalWeight = 0;
            foreach (KeyValuePair<Good, int> good in order.GoodsList)
            {
                totalWeight += good.Value * good.Key.Weight;
            }
            if (courier.CurrentCapacity >= totalWeight)
            {
                return true;
            }
            return false;
        }
    }
}
