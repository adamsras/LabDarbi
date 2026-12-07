using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab4.WpfRecipes.ViewModels;

public class RecipeListViewModel : BaseViewModel
{
    private const int MaxMin = 1440;

    private readonly IRecipeRepository _repo;
    private readonly ICategoryRepository _catRepo;

    public RecipeListViewModel(IRecipeRepository repo, ICategoryRepository catRepo)
    {
        _repo = repo;
        _catRepo = catRepo;

        LoadRecipesCommand = new RelayCommand(LoadRecipes);
        SelectRecipeCommand = new RelayCommand(LoadIngr);
        SearchCommand = new RelayCommand(Search);
        ClearSearchCommand = new RelayCommand(Clear);
        SaveCommand = new RelayCommand(Save, CanSave);
        CancelEditCommand = new RelayCommand(Fill, () => SelectedRecipe != null);
    }

    public ICommand LoadRecipesCommand { get; }
    public ICommand SelectRecipeCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand ClearSearchCommand { get; }
    public IRelayCommand SaveCommand { get; }
    public IRelayCommand CancelEditCommand { get; }

    public ObservableCollection<Recipe> Recipes { get; } = new();
    public ObservableCollection<Ingredient> Ingredients { get; } = new();
    public ObservableCollection<Category> Categories { get; } = new();

    private Recipe? _sel;
    public Recipe? SelectedRecipe
    {
        get => _sel;
        set
        {
            if (SetProperty(ref _sel, value))
            {
                Fill();
                SaveCommand.NotifyCanExecuteChanged();
                CancelEditCommand.NotifyCanExecuteChanged();
            }
        }
    }

    private bool _empty;
    public bool IsCollectionEmpty
    {
        get => _empty;
        set => SetProperty(ref _empty, value);
    }

    private string? _err;
    public string? ErrorMessage
    {
        get => _err;
        set => SetProperty(ref _err, value);
    }

    private string? _status;
    public string? StatusMessage
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    private string? _sName;
    public string? SearchName
    {
        get => _sName;
        set => SetProperty(ref _sName, value);
    }

    private string? _sDesc;
    public string? SearchDescription
    {
        get => _sDesc;
        set => SetProperty(ref _sDesc, value);
    }

    private string? _sIng;
    public string? SearchIngredient
    {
        get => _sIng;
        set => SetProperty(ref _sIng, value);
    }

    private Category? _sCat;
    public Category? SelectedCategory
    {
        get => _sCat;
        set => SetProperty(ref _sCat, value);
    }

    private bool _timeOn;
    public bool IsMaxTimeFilterEnabled
    {
        get => _timeOn;
        set => SetProperty(ref _timeOn, value);
    }

    private double _maxTime = 30;
    public double MaxTime
    {
        get => _maxTime;
        set => SetProperty(ref _maxTime, value);
    }

    private string? _eName;
    public string? EditName
    {
        get => _eName;
        set
        {
            if (SetProperty(ref _eName, value))
                SaveCommand.NotifyCanExecuteChanged();
        }
    }

    private string? _eDesc;
    public string? EditDescription
    {
        get => _eDesc;
        set
        {
            if (SetProperty(ref _eDesc, value))
                SaveCommand.NotifyCanExecuteChanged();
        }
    }

    private string? _eTime;
    public string? EditPreparationTime
    {
        get => _eTime;
        set
        {
            if (SetProperty(ref _eTime, value))
                SaveCommand.NotifyCanExecuteChanged();
        }
    }

    private Category? _eCat;
    public Category? EditCategory
    {
        get => _eCat;
        set
        {
            if (SetProperty(ref _eCat, value))
                SaveCommand.NotifyCanExecuteChanged();
        }
    }

    public void Initialize()
    {
        try
        {
            Categories.Clear();
            foreach (var c in _catRepo.GetAll())
                Categories.Add(c);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Neizdevās ielādēt kategorijas: {ex.Message}";
        }

        LoadRecipes();
    }

    public void LoadRecipes()
    {
        Show(() => _repo.GetAll());
    }

    private void LoadIngr()
    {
        Ingredients.Clear();
        if (SelectedRecipe == null)
            return;

        try
        {
            foreach (var i in _repo.GetIngredientsByRecipeId(SelectedRecipe.Id))
                Ingredients.Add(i);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Neizdevās ielādēt sastāvdaļas: {ex.Message}";
        }
    }

    private void Show(Func<IEnumerable<Recipe>> src)
    {
        try
        {
            var list = src().ToList();
            Recipes.Clear();
            foreach (var r in list)
                Recipes.Add(r);
        }
        catch (Exception ex)
        {
            Recipes.Clear();
            ErrorMessage = $"Neizdevās ielādēt receptes: {ex.Message}";
        }

        IsCollectionEmpty = Recipes.Count == 0;
    }

    private RecipeSearchCriteria Criteria()
    {
        return new RecipeSearchCriteria
        {
            Name = SearchName,
            Description = SearchDescription,
            IngredientName = SearchIngredient,
            Category = SelectedCategory,
            MaxPreparationTime = IsMaxTimeFilterEnabled ? (int)MaxTime : null
        };
    }

    private void Search()
    {
        Show(() => _repo.Search(Criteria()));
    }

    private void Clear()
    {
        SearchName = null;
        SearchDescription = null;
        SearchIngredient = null;
        SelectedCategory = null;
        IsMaxTimeFilterEnabled = false;
        MaxTime = 30;
        LoadRecipes();
    }

    private void Fill()
    {
        EditName = SelectedRecipe?.Name;
        EditDescription = SelectedRecipe?.Description;
        EditPreparationTime = SelectedRecipe?.PreparationTimeMinutes.ToString();
        EditCategory = SelectedRecipe?.Category;
        ErrorMessage = null;
        StatusMessage = null;
    }

    private bool CanSave()
    {
        return SelectedRecipe != null
            && !string.IsNullOrWhiteSpace(EditName)
            && !string.IsNullOrWhiteSpace(EditPreparationTime);
    }

    private void Save()
    {
        if (SelectedRecipe == null)
            return;

        ErrorMessage = null;
        StatusMessage = null;

        if (!int.TryParse(EditPreparationTime?.Trim(), out var min) || min < 0 || min > MaxMin)
        {
            ErrorMessage = $"Pagatavošanas laikam jābūt veselam skaitlim no 0 līdz {MaxMin} minūtēm.";
            return;
        }

        var r = new Recipe
        {
            Id = SelectedRecipe.Id,
            Name = EditName!.Trim(),
            Description = string.IsNullOrWhiteSpace(EditDescription) ? null : EditDescription.Trim(),
            PreparationTimeMinutes = min,
            CategoryId = EditCategory?.Id
        };

        var errs = new List<ValidationResult>();
        if (!Validator.TryValidateObject(r, new ValidationContext(r), errs, true))
        {
            ErrorMessage = string.Join(Environment.NewLine, errs.Select(ErrText));
            return;
        }

        var id = r.Id;
        try
        {
            _repo.Update(r);
        }
        catch (DbUpdateException ex)
        {
            ErrorMessage = $"Neizdevās saglabāt izmaiņas datu bāzē: {ex.GetBaseException().Message}";
            return;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Neizdevās saglabāt izmaiņas: {ex.Message}";
            return;
        }

        Search();
        SelectedRecipe = Recipes.FirstOrDefault(x => x.Id == id);
        LoadIngr();
        StatusMessage = "Izmaiņas saglabātas.";
    }

    private static string ErrText(ValidationResult v)
    {
        var m = v.MemberNames.FirstOrDefault();
        var f = m switch
        {
            nameof(Recipe.Name) => "Nosaukums",
            nameof(Recipe.Description) => "Apraksts",
            _ => m ?? "Lauks"
        };

        var len = typeof(Recipe).GetProperty(m ?? string.Empty)?
            .GetCustomAttributes(typeof(StringLengthAttribute), true)
            .Cast<StringLengthAttribute>()
            .FirstOrDefault();

        if (len != null && v.ErrorMessage?.Contains(len.MaximumLength.ToString()) == true)
            return $"{f}: maksimālais garums ir {len.MaximumLength} simboli.";

        return $"{f}: lauks ir obligāts.";
    }
}
