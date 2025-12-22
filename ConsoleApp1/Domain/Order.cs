using System;

namespace LogisticsSystem
{
    class Order
    {
        public int Id { get; }
        public Dictionary<Good, int> GoodsList { get; }

        public Order(int id, Dictionary<Good, int> goodsList)
        {
            Id = id;
            GoodsList = goodsList;
        }
    }
}
