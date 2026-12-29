using Lab5.RecipesMAUI.ViewModels;

namespace Lab5.RecipesMAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
