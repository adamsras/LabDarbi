using Lab5.RecipesData.Models;
using Lab5.RecipesMAUI.ViewModels;

namespace Lab5.RecipesMAUI
{
    [QueryProperty(nameof(Recipe), "Recipe")]
    public partial class IngredientsPage : ContentPage
    {
        private readonly IngredientsPageViewModel _viewModel;

        public IngredientsPage(IngredientsPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }

        // Šeit Shell ieliek parametru "Recipe"
        public Recipe? Recipe
        {
            get => _viewModel.Recipe;
            set => _viewModel.Recipe = value;
        }
    }
}
