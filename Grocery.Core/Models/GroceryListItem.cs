namespace Grocery.Core.Models
{
    public class GroceryListItem : Model
    {
        public int GroceryListId { get; set; } //De properties van de variabelen
        public int ProductId { get; set; }
        public int Amount { get; set; }
        
        public GroceryListItem(int id, int groceryListId, int productId, int amount) : base(id, "")
        {
            groceryListId = groceryListId;
            ProductId = productId;
            Amount = amount;

            //De waarden van de properties
        }

        public Product Product { get; set; } = new(0, "None", 0);
    }
}
