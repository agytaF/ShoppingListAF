using System.Collections.ObjectModel;

namespace ShoppingListAF.Models
{
    public class AllCategoriesModel
    {
        public ObservableCollection<CategoryModel> Categories { get; set; }
        public AllCategoriesModel()
        {
            Categories = new ObservableCollection<CategoryModel>();

            //Categories.Add(new CategoryModel()
            //{
            //    Id = 1,
            //    Name = "Test",
            //    Products = new ObservableCollection<ProductModel>()
            //    {
            //        new ProductModel() {
            //            Id = 1,
            //            Name = "Test",
            //            Quantity = 1,
            //            Unit = ProductModel.UnitType.Piece,

            //        },
            //        new ProductModel() {
            //            Id = 2,
            //            Name = "TestDwa",
            //            Quantity = 1,

            //        },
            //    }
            //});
        }
    }
}
