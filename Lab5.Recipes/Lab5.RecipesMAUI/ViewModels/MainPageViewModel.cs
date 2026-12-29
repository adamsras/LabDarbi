using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lab5.RecipesData.Interfaces;
using Lab5.RecipesData.Models;
using Lab5.RecipesMAUI.Messages;

namespace Lab5.RecipesMAUI.ViewModels
{
    public class MainPageViewModel : ViewModelBase
    {
        private readonly IRecipeDataRepository _repository;

        public MainPageViewModel(IRecipeDataRepository repository)
        {
            _repository = repository;

            LoadCommand = new AsyncRelayCommand(LoadDataAsync);
            SearchCommand = new AsyncRelayCommand(SearchAsync);
            ShowDetailsCommand = new AsyncRelayCommand(ShowDetailsAsync);

            WeakReferenceMessenger.Default.Register<RecipeUpdatedMessage>(
                this, (recipient, message) => ((MainPageViewModel)recipient).ReplaceRecipe(message.Value));

            LoadCommand.Execute(null);
        }

        public IAsyncRelayCommand LoadCommand { get; }
        public IAsyncRelayCommand SearchCommand { get; }
        public IAsyncRelayCommand ShowDetailsCommand { get; }

        public ObservableCollection<Recipe> Recipes { get; } = new();

        private string _title = "Ielādē...";
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private Recipe? _selectedRecipe;
        public Recipe? SelectedRecipe
        {
            get => _selectedRecipe;
            set => SetProperty(ref _selectedRecipe, value);
        }

        private string? _searchName;
        public string? SearchName
        {
            get => _searchName;
            set => SetProperty(ref _searchName, value);
        }

        private string? _searchDescription;
        public string? SearchDescription
        {
            get => _searchDescription;
            set => SetProperty(ref _searchDescription, value);
        }

        private string? _searchIngredient;
        public string? SearchIngredient
        {
            get => _searchIngredient;
            set => SetProperty(ref _searchIngredient, value);
        }

        private async Task LoadDataAsync()
        {
            SearchName = SearchDescription = SearchIngredient = null;
            await RunQueryAsync(() => _repository.GetListAsync());
        }

        private async Task SearchAsync()
        {
            await RunQueryAsync(() => _repository.SearchAsync(SearchName, SearchDescription, SearchIngredient));
        }

        private async Task RunQueryAsync(Func<Task<Recipe[]>> query)
        {
            IsBusy = true;
            ErrorMessage = null;
            Title = "Ielādē...";
            try
            {
                var data = await query();
                Recipes.Clear();
                foreach (var recipe in data)
                {
                    Recipes.Add(recipe);
                }
                Title = $"Recepšu skaits: {Recipes.Count}";
            }
            catch (Exception ex)
            {
                Title = "Dati nav ielādēti";
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ShowDetailsAsync()
        {
            if (SelectedRecipe == null)
            {
                return;
            }

            var parameters = new ShellNavigationQueryParameters
            {
                { "Recipe", SelectedRecipe }
            };
            await Shell.Current.GoToAsync("//IngredientsPage", parameters);

            // Lai to pašu recepti var atvērt vēlreiz
            SelectedRecipe = null;
        }

        private void ReplaceRecipe(Recipe updated)
        {
            for (var i = 0; i < Recipes.Count; i++)
            {
                if (Recipes[i].Id == updated.Id)
                {
                    Recipes[i] = updated;
                    return;
                }
            }
        }
    }
}
