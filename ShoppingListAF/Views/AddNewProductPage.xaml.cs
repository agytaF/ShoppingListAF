namespace ShoppingListAF.Views;

public partial class AddNewProductPage : ContentPage
{
    Dictionary<string, int> categories = new Dictionary<string, int>();
    public AddNewProductPage()
    {
        InitializeComponent();

        loadCategoryFromFile();
        CategoryPicker.ItemsSource = new List<string>(categories.Keys);
    }

    private void OnAddProductButtonClicked(object sender, EventArgs e)
    {
        int id = Guid.NewGuid().GetHashCode();
        string productName = ProductNameEntry.Text;
        double quantity = Double.Parse(QuantityEntry.Text);
        var selectedUnit = UnitTypePicker.SelectedItem;
        string selectedUnitString = selectedUnit.ToString();
        string selectedCategory = CategoryPicker.SelectedItem.ToString();
        saveToFile(id, productName, quantity, selectedUnitString, selectedCategory);
        returnToMainPage();
    }
    private async void returnToMainPage()
    {
        await Shell.Current.GoToAsync(nameof(MainPageView));
    }
    private void saveToFile(int id, string productName, double quantity, string selectedUnit, string selectedCategory)
    {
        string[] existingLines;

        int categoryId = categories.FirstOrDefault(c => c.Key == selectedCategory).Value;

        string data = $"{id};{productName};{quantity};{selectedUnit};{categoryId}";
        string fileName = "savefile.csv";
        string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        if (File.Exists(filePath))
        {
            existingLines = File.ReadAllLines(filePath);
            var linesList = existingLines.ToList();
            linesList.Add(data);
            existingLines = linesList.ToArray();
            File.WriteAllLines(filePath, existingLines);
            return;
        }
        File.WriteAllText(filePath, data);
    }
    private void loadCategoryFromFile()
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
                categories[categoryName] = categoryId;
            }
        }

    }
}