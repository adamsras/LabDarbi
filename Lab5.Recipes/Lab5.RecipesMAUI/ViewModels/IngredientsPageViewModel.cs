using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lab5.RecipesData.Interfaces;
using Lab5.RecipesData.Models;
using Lab5.RecipesMAUI.Messages;

namespace Lab5.RecipesMAUI.ViewModels
{
    public class IngredientsPageViewModel : ViewModelBase
    {
        // Tādi paši ierobežojumi kā 2. darba modelī
        private const int NameMaxLength = 100;
        private const int DescriptionMaxLength = 2000;
        private const int MaxPreparationTime = 1440;
        private const int UnitMaxLength = 20;
        private const decimal MinQuantity = 0.01m;
        private const decimal MaxQuantity = 99999999.99m;

        private static readonly Category NoCategory = new() { Name = "Bez kategorijas" };

        private readonly IRecipeDataRepository _recipeRepository;
        private readonly ICategoryDataRepository _categoryRepository;
        private readonly IIngredientDataRepository _ingredientRepository;

        public IngredientsPageViewModel(IRecipeDataRepository recipeRepository,
            ICategoryDataRepository categoryRepository,
            IIngredientDataRepository ingredientRepository)
        {
            _recipeRepository = recipeRepository;
            _categoryRepository = categoryRepository;
            _ingredientRepository = ingredientRepository;

            LoadIngredientsCommand = new AsyncRelayCommand(LoadIngredientsAsync);

            EditRecipeCommand = new AsyncRelayCommand(StartEditRecipeAsync, () => Recipe != null);
            SaveRecipeCommand = new AsyncRelayCommand(SaveRecipeAsync, CanSaveRecipe);
            CancelRecipeCommand = new RelayCommand(CancelEditRecipe);

            SaveIngredientCommand = new AsyncRelayCommand(SaveIngredientAsync, CanSaveIngredient);
            CancelIngredientCommand = new RelayCommand(CancelEditIngredient);
            DeleteIngredientCommand = new RelayCommand(() => IsDeleteConfirmationVisible = true,
                () => SelectedIngredient != null);
            ConfirmDeleteIngredientCommand = new AsyncRelayCommand(DeleteIngredientAsync);
            CancelDeleteIngredientCommand = new RelayCommand(() => IsDeleteConfirmationVisible = false);
        }

        public IAsyncRelayCommand LoadIngredientsCommand { get; }

        public IAsyncRelayCommand EditRecipeCommand { get; }
        public IAsyncRelayCommand SaveRecipeCommand { get; }
        public IRelayCommand CancelRecipeCommand { get; }

        public IAsyncRelayCommand SaveIngredientCommand { get; }
        public IRelayCommand CancelIngredientCommand { get; }
        public IRelayCommand DeleteIngredientCommand { get; }
        public IAsyncRelayCommand ConfirmDeleteIngredientCommand { get; }
        public IRelayCommand CancelDeleteIngredientCommand { get; }

        public ObservableCollection<Ingredient> Ingredients { get; } = new();
        public ObservableCollection<Category> Categories { get; } = new();

        private Recipe? _recipe;
        public Recipe? Recipe
        {
            get => _recipe;
            set
            {
                if (SetProperty(ref _recipe, value))
                {
                    IsEditingRecipe = false;
                    SelectedIngredient = null;
                    OnPropertyChanged(nameof(PreparationTimeText));
                    EditRecipeCommand.NotifyCanExecuteChanged();
                    LoadIngredientsCommand.Execute(null);
                }
            }
        }

        public string? PreparationTimeText => Recipe == null ? null : $"{Recipe.PreparationTimeMinutes} min";

        #region Receptes labošana

        private bool _isEditingRecipe;
        public bool IsEditingRecipe
        {
            get => _isEditingRecipe;
            set
            {
                if (SetProperty(ref _isEditingRecipe, value))
                {
                    OnPropertyChanged(nameof(IsViewingRecipe));
                    OnPropertyChanged(nameof(IsIngredientListVisible));
                }
            }
        }

        public bool IsViewingRecipe => !IsEditingRecipe;

        private string? _editName;
        public string? EditName
        {
            get => _editName;
            set
            {
                if (SetProperty(ref _editName, value))
                {
                    NameError = ValidateRequired(value, NameMaxLength);
                    SaveRecipeCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editDescription;
        public string? EditDescription
        {
            get => _editDescription;
            set
            {
                if (SetProperty(ref _editDescription, value))
                {
                    DescriptionError = ValidateMaxLength(value, DescriptionMaxLength);
                    SaveRecipeCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editPreparationTime;
        public string? EditPreparationTime
        {
            get => _editPreparationTime;
            set
            {
                if (SetProperty(ref _editPreparationTime, value))
                {
                    PreparationTimeError = ValidatePreparationTime(value);
                    SaveRecipeCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private Category? _editCategory;
        public Category? EditCategory
        {
            get => _editCategory;
            set => SetProperty(ref _editCategory, value);
        }

        private string? _nameError;
        public string? NameError
        {
            get => _nameError;
            set
            {
                if (SetProperty(ref _nameError, value))
                {
                    OnPropertyChanged(nameof(HasNameError));
                }
            }
        }

        public bool HasNameError => NameError != null;

        private string? _descriptionError;
        public string? DescriptionError
        {
            get => _descriptionError;
            set
            {
                if (SetProperty(ref _descriptionError, value))
                {
                    OnPropertyChanged(nameof(HasDescriptionError));
                }
            }
        }

        public bool HasDescriptionError => DescriptionError != null;

        private string? _preparationTimeError;
        public string? PreparationTimeError
        {
            get => _preparationTimeError;
            set
            {
                if (SetProperty(ref _preparationTimeError, value))
                {
                    OnPropertyChanged(nameof(HasPreparationTimeError));
                }
            }
        }

        public bool HasPreparationTimeError => PreparationTimeError != null;

        private async Task StartEditRecipeAsync()
        {
            var recipe = Recipe;
            if (recipe == null)
            {
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var categories = await _categoryRepository.GetListAsync();
                if (Recipe != recipe)
                {
                    // Pa to laiku atvērta cita recepte
                    return;
                }

                Categories.Clear();
                Categories.Add(NoCategory);
                foreach (var category in categories)
                {
                    Categories.Add(category);
                }

                EditName = recipe.Name;
                EditDescription = recipe.Description;
                EditPreparationTime = recipe.PreparationTimeMinutes.ToString();
                EditCategory = Categories.FirstOrDefault(c => c.Id == recipe.CategoryId) ?? NoCategory;

                SelectedIngredient = null;
                IsEditingRecipe = true;
            }
            catch (Exception ex)
            {
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void CancelEditRecipe()
        {
            IsEditingRecipe = false;
            ErrorMessage = null;
        }

        private bool CanSaveRecipe()
        {
            return Recipe != null
                && NameError == null
                && DescriptionError == null
                && PreparationTimeError == null;
        }

        private async Task SaveRecipeAsync()
        {
            var recipe = Recipe;
            if (recipe == null)
            {
                return;
            }

            var category = EditCategory == NoCategory ? null : EditCategory;
            var updated = new Recipe
            {
                Id = recipe.Id,
                Name = EditName!.Trim(),
                Description = string.IsNullOrWhiteSpace(EditDescription) ? null : EditDescription.Trim(),
                PreparationTimeMinutes = int.Parse(EditPreparationTime!),
                CategoryId = category?.Id,
                Category = category
            };

            IsBusy = true;
            ErrorMessage = null;
            try
            {
                await _recipeRepository.UpdateRecipeAsync(updated);

                WeakReferenceMessenger.Default.Send(new RecipeUpdatedMessage(updated));

                if (Recipe == recipe)
                {
                    Recipe = updated;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion

        #region Sastāvdaļu labošana un dzēšana

        private Ingredient? _selectedIngredient;
        public Ingredient? SelectedIngredient
        {
            get => _selectedIngredient;
            set
            {
                if (SetProperty(ref _selectedIngredient, value))
                {
                    EditIngredientName = value?.Name;
                    EditQuantity = value?.Quantity.ToString("0.##");
                    EditUnit = value?.Unit;
                    IsDeleteConfirmationVisible = false;

                    OnPropertyChanged(nameof(IsIngredientSelected));
                    OnPropertyChanged(nameof(IsIngredientListVisible));
                    SaveIngredientCommand.NotifyCanExecuteChanged();
                    DeleteIngredientCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public bool IsIngredientSelected => SelectedIngredient != null;

        // Forma un saraksts kopā telefonā neietilpst
        public bool IsIngredientListVisible => !IsEditingRecipe && !IsIngredientSelected;

        private string? _editIngredientName;
        public string? EditIngredientName
        {
            get => _editIngredientName;
            set
            {
                if (SetProperty(ref _editIngredientName, value))
                {
                    IngredientNameError = ValidateRequired(value, NameMaxLength);
                    SaveIngredientCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editQuantity;
        public string? EditQuantity
        {
            get => _editQuantity;
            set
            {
                if (SetProperty(ref _editQuantity, value))
                {
                    QuantityError = ValidateQuantity(value);
                    SaveIngredientCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private string? _editUnit;
        public string? EditUnit
        {
            get => _editUnit;
            set
            {
                if (SetProperty(ref _editUnit, value))
                {
                    UnitError = ValidateRequired(value, UnitMaxLength);
                    SaveIngredientCommand.NotifyCanExecuteChanged();
                }
            }
        }

        private bool _isDeleteConfirmationVisible;
        public bool IsDeleteConfirmationVisible
        {
            get => _isDeleteConfirmationVisible;
            set => SetProperty(ref _isDeleteConfirmationVisible, value);
        }

        private string? _ingredientNameError;
        public string? IngredientNameError
        {
            get => _ingredientNameError;
            set
            {
                if (SetProperty(ref _ingredientNameError, value))
                {
                    OnPropertyChanged(nameof(HasIngredientNameError));
                }
            }
        }

        public bool HasIngredientNameError => IngredientNameError != null;

        private string? _quantityError;
        public string? QuantityError
        {
            get => _quantityError;
            set
            {
                if (SetProperty(ref _quantityError, value))
                {
                    OnPropertyChanged(nameof(HasQuantityError));
                }
            }
        }

        public bool HasQuantityError => QuantityError != null;

        private string? _unitError;
        public string? UnitError
        {
            get => _unitError;
            set
            {
                if (SetProperty(ref _unitError, value))
                {
                    OnPropertyChanged(nameof(HasUnitError));
                }
            }
        }

        public bool HasUnitError => UnitError != null;

        private async Task LoadIngredientsAsync()
        {
            Ingredients.Clear();
            var recipe = Recipe;
            if (recipe == null)
            {
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var data = await _recipeRepository.GetIngredientsAsync(recipe.Id);
                if (Recipe != recipe)
                {
                    // Pa to laiku atvērta cita recepte
                    return;
                }

                Ingredients.Clear();
                foreach (var ingredient in data)
                {
                    Ingredients.Add(ingredient);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void CancelEditIngredient()
        {
            SelectedIngredient = null;
            ErrorMessage = null;
        }

        private bool CanSaveIngredient()
        {
            return SelectedIngredient != null
                && IngredientNameError == null
                && QuantityError == null
                && UnitError == null;
        }

        private async Task SaveIngredientAsync()
        {
            if (Recipe == null || SelectedIngredient == null || !TryParseQuantity(EditQuantity, out var quantity))
            {
                return;
            }

            var recipeId = Recipe.Id;
            var ingredient = new Ingredient
            {
                Id = SelectedIngredient.Id,
                Name = EditIngredientName!.Trim(),
                Quantity = quantity,
                Unit = EditUnit!.Trim()
            };

            await RunIngredientChangeAsync(() => _ingredientRepository.UpdateIngredientAsync(recipeId, ingredient));
        }

        private async Task DeleteIngredientAsync()
        {
            if (Recipe == null || SelectedIngredient == null)
            {
                return;
            }

            var recipeId = Recipe.Id;
            var ingredientId = SelectedIngredient.Id;
            await RunIngredientChangeAsync(() => _ingredientRepository.DeleteIngredientAsync(recipeId, ingredientId));
        }

        private async Task RunIngredientChangeAsync(Func<Task> change)
        {
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                await change();
                SelectedIngredient = null;
                await LoadIngredientsAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = DescribeError(ex);
            }
            finally
            {
                IsBusy = false;
                IsDeleteConfirmationVisible = false;
            }
        }

        #endregion

        #region Validācija

        private static string? ValidateRequired(string? value, int maxLength)
        {
            return string.IsNullOrWhiteSpace(value)
                ? "Lauks ir obligāts."
                : ValidateMaxLength(value, maxLength);
        }

        private static string? ValidateMaxLength(string? value, int maxLength)
        {
            return (value?.Trim().Length ?? 0) > maxLength
                ? $"Ne vairāk kā {maxLength} simboli."
                : null;
        }

        private static string? ValidatePreparationTime(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "Lauks ir obligāts.";
            }

            return int.TryParse(value, out var minutes) && minutes is >= 0 and <= MaxPreparationTime
                ? null
                : $"Ievadiet veselu skaitli no 0 līdz {MaxPreparationTime}.";
        }

        private static string? ValidateQuantity(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "Lauks ir obligāts.";
            }

            if (!TryParseQuantity(value, out var quantity))
            {
                return "Ievadiet skaitli.";
            }

            if (quantity is < MinQuantity or > MaxQuantity)
            {
                return $"Daudzumam jābūt no {MinQuantity} līdz {MaxQuantity}.";
            }

            return decimal.Round(quantity, 2) != quantity
                ? "Ne vairāk kā 2 cipari aiz komata."
                : null;
        }

        // Der gan komats, gan punkts
        private static bool TryParseQuantity(string? value, out decimal quantity)
        {
            return decimal.TryParse(value?.Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out quantity);
        }

        #endregion
    }
}
