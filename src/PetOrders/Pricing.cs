using System;

namespace PetOrders
{
    public static class Pricing
    {
        private const decimal DiscountRate = 0.75m;

        public static decimal WithDiscount(decimal price, bool hasOrdersLastMonth)
        {
            if (hasOrdersLastMonth)
            {
                return price;
            }

            return Math.Round(price * DiscountRate, 2, MidpointRounding.AwayFromZero);
        }
    }
}
