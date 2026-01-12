using System.Windows.Input;
using static ShoppingListAF.Models.ProductModel;

namespace ShoppingListAF.Controls;

public partial class ProductControl : ContentView
{
    public ProductControl()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty ProductIdProperty =
        BindableProperty.Create(nameof(ProductId), typeof(int), typeof(ProductControl), 0);
    public static readonly BindableProperty ProductNameProperty =
        BindableProperty.Create(nameof(ProductName), typeof(string), typeof(ProductControl), string.Empty);
    public static readonly BindableProperty QuantityProperty =
        BindableProperty.Create(nameof(Quantity), typeof(double), typeof(ProductControl), 1.00);
    public static readonly BindableProperty IsPurchasedProperty =
        BindableProperty.Create(nameof(IsPurchased), typeof(bool), typeof(ProductControl), false);
    public static readonly BindableProperty UnitTypeProperty =
        BindableProperty.Create(nameof(UnitTypeVariable), typeof(UnitType), typeof(ProductControl), null);

    public static readonly BindableProperty DeleteProductProperty =
        BindableProperty.Create(nameof(DeleteProduct), typeof(ICommand), typeof(ProductControl), null);
    public Color color => IsPurchased ? Colors.Green : Colors.Black;
    public int ProductId
    {
        get => (int)GetValue(ProductIdProperty);
        set => SetValue(ProductIdProperty, value);
    }
    public string ProductName
    {
        get => (string)GetValue(ProductNameProperty);
        set => SetValue(ProductNameProperty, value);
    }
    public double Quantity
    {
        get => (double)GetValue(QuantityProperty);
        set => SetValue(QuantityProperty, value);
    }
    public bool IsPurchased
    {
        get => (bool)GetValue(IsPurchasedProperty);
        set => SetValue(IsPurchasedProperty, value);
    }

    public UnitType UnitTypeVariable
    {
        get => (UnitType)GetValue(UnitTypeProperty);
        set => SetValue(UnitTypeProperty, value);
    }

    public string UnitTypeString => Enum.GetName(UnitTypeVariable.GetType(), UnitTypeVariable);

    public ICommand DeleteProduct
    {
        get => (ICommand)GetValue(DeleteProductProperty);
        set => SetValue(DeleteProductProperty, value);
    }

    private void IncreaseQuantity(object sender, EventArgs e)
    {
        Quantity += 1;
        if (UnitTypeString == "Piece")
        {
            Quantity = Math.Round(Quantity);
        }
    }

    private void DecreaseQuantity(object sender, EventArgs e)
    {
        if (Quantity > 1)
            Quantity -= 1;
        if (UnitTypeString == "Piece")
        {
            Quantity = Math.Round(Quantity);
        }
    }

    private void HandleQuantityChanged(object sender, TextChangedEventArgs e)
    {
        double userInput;
        userInput = Double.Parse(e.NewTextValue);
        Quantity = userInput;
    }
    private void toggleBought(object sender, EventArgs e)
    {
        IsPurchased = !IsPurchased;
    }

    private void OnQuantityTextChanged(object sender, TextChangedEventArgs e)
    {
        if (UnitTypeString == "Piece")
        {
            Quantity = Math.Round(Quantity);
        }
        
    }
}