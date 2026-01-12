using static ShoppingListAF.Models.ProductModel;

namespace ShoppingListAF.Views;

public partial class MainPageView : ContentPage
{
    public MainPageView()
    {
        InitializeComponent();
        BindingContext = new Models.AllCategoriesModel();
        loadCategoryFromFile();
        loadFromFile();
    }
    public void loadFromFile()
    {
        string fileName = "savefile.csv";
        string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        if (File.Exists(filePath))
        {
            string[] data = File.ReadAllLines(filePath);
            for (int i = 0; i < data.Length; i++)
            {
                string[] productData = data[i].Split(';');
                int id = int.Parse(productData[0]);
                string productName = productData[1];
                double quantity = double.Parse(productData[2]);
                string unitTypeString = productData[3];

                UnitType unitType = (UnitType)Enum.Parse(typeof(UnitType), unitTypeString);

                var product = new Models.ProductModel
                {
                    Id = id,
                    Name = productName,
                    Quantity = quantity,
                    Unit = unitType,
                    IsPurchased = false
                };
                var categories = ((Models.AllCategoriesModel)BindingContext).Categories;
                categories.FirstOrDefault(c => c.Id == int.Parse(productData[4]))?.Products.Add(product);

            }
        }
        else
        {
            File.Create(filePath).Dispose();
        }
    }
    public void loadCategoryFromFile()
    {
        string fileName = "categories.csv";
        string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        if (File.Exists(filePath))
        {
            string[] data = File.ReadAllLines(filePath);
            for (int i = 0; i < data.Length; i++)
            {
                string[] line = data[i].Split(';');
                string categoryName = line[0];
                int categoryId = int.Parse(line[1]);

                ((Models.AllCategoriesModel)BindingContext).Categories.Add(new Models.CategoryModel { Id = categoryId, Name = categoryName });
            }
        }
        else
        {
            File.Create(filePath).Dispose();
        }
    }
    private async void OnAddNewProductButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddNewProductPage));
    }

    private async void OnAddNewCategoryClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddNewCategoryPage));
    }
}