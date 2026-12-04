namespace HimmelbarProjekt.Models
{
    public class OrderModel
    {
        public int orderId { get; set; }
        public int tableId { get; set; }
        public decimal price { get; set; }

        //Kunne også være en enum, men bliver måske kringlet ift database - er nok nemmere at holde som string
        public string status { get; set; } = "";
        public int userId { get; set; }

        public List<ItemModel>? items { get; set; }

    }
}
