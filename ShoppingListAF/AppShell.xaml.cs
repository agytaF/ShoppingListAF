namespace ShoppingListAF
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.AddNewProductPage), typeof(Views.AddNewProductPage));
            Routing.RegisterRoute(nameof(Views.MainPageView), typeof(Views.MainPageView));
            Routing.RegisterRoute(nameof(Views.AddNewCategoryPage), typeof(Views.AddNewCategoryPage));
        }
    }
}
