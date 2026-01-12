using ShoppingListAF.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShoppingListAF.Controls;

public partial class CategoryControl : ContentView
{
    public ICommand DeleteProduct { get; }
    public CategoryControl()
    {
        InitializeComponent();

        DeleteProduct = new Command<int>(OnDeleteProduct);
    }
    public static readonly BindableProperty CategoryNameProperty =
        BindableProperty.Create(nameof(CategoryName), typeof(string), typeof(CategoryControl), "Zabawki :D");

    public string CategoryName
    {
        get => (string)GetValue(CategoryNameProperty);
        set => SetValue(CategoryNameProperty, value);
    }
    public static readonly BindableProperty ProductsProperty =
        BindableProperty.Create(nameof(Products), typeof(ObservableCollection<ProductModel>), typeof(CategoryControl), new ObservableCollection<ProductModel>());

    public ObservableCollection<ProductModel> Products
    {
        get => (ObservableCollection<ProductModel>)GetValue(ProductsProperty);
        set => SetValue(ProductsProperty, value);
    }

    private void OnDeleteProduct(int productId)
    {
        var productToRemove = Products.FirstOrDefault(p => p.Id == productId);
        if (productToRemove != null)
        {
            Products.Remove(productToRemove);
        }
    }

}