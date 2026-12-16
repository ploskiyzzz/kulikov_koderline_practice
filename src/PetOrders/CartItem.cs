namespace PetOrders
{
    public class CartItem
    {
        public int ProductItemId { get; set; }
        public string ProductName { get; set; }
        public string SizeValue { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public decimal Sum
        {
            get { return Price * Quantity; }
        }
    }
}
