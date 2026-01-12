namespace ShoppingListAF.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Quantity { get; set; } = 0;
        public UnitType Unit { get; set; } = UnitType.Piece;
        public enum UnitType
        {
            Piece,
            Kilogram,
            Liter,
            Pound,
            Ounce
        }
        public bool IsPurchased { get; set; } = false;
    }
}
