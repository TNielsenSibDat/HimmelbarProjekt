namespace HimmelbarProjekt.Models
{
    public class ItemModel
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = "";
        public int Amount   { get; set; }
        public decimal Price { get; set; }
        public int Type { get; set; }

        public List<IngredientModel> Ingredients { get; set; }
        = new();
    }
}
