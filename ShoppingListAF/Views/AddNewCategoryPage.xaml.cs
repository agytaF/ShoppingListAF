namespace ShoppingListAF.Views;

public partial class AddNewCategoryPage : ContentPage
{
	public AddNewCategoryPage()
	{
		InitializeComponent();
	}

    private void OnAddCategoryButtonClicked(object sender, EventArgs e)
    {
        saveToFile(CategoryNameEntry.Text, Guid.NewGuid().GetHashCode());
        returnToMainPage();
    }
    private void saveToFile(string categoryName, int categoryId)
    {
        string data = $"{categoryName};{categoryId}";
        string fileName = "categories.csv";
        string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        if (File.Exists(filePath))
        {
            string[] existingLines = File.ReadAllLines(filePath);
            var linesList = existingLines.ToList();
            linesList.Add(data);
            existingLines = linesList.ToArray();
            File.WriteAllLines(filePath, existingLines);
            return;
        }
        File.WriteAllText(filePath, data);
    }
    private async void returnToMainPage()
    {
        await Shell.Current.GoToAsync(nameof(MainPageView));
    }
}