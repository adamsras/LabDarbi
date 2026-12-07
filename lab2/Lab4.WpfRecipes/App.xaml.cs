using System.Windows;
using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Lab2.DataAccess.Services;
using Lab4.WpfRecipes.ViewModels;

namespace Lab4.WpfRecipes;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var db = new RecipeDbContext();
        IRecipeRepository repo = new RecipeRepositoryService(db);
        ICategoryRepository catRepo = new CategoryRepositoryService(db);
        var vm = new RecipeListViewModel(repo, catRepo);

        var w = new MainWindow { DataContext = vm };
        w.Show();

        vm.Initialize();
    }
}
