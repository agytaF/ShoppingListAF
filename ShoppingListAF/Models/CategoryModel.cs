using System.Collections.ObjectModel;

namespace ShoppingListAF.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ObservableCollection<ProductModel> Products { get; set; } = new ObservableCollection<ProductModel>();

    }
}
