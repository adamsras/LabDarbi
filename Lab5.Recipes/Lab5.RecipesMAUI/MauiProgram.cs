using Lab5.RecipesData.Interfaces;
using Lab5.RecipesData.Services;
using Lab5.RecipesMAUI.ViewModels;
using Microsoft.Extensions.Logging;

namespace Lab5.RecipesMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri(RecipeApiConstants.BaseAddress),
                Timeout = TimeSpan.FromSeconds(15)
            });
            builder.Services.AddSingleton<IRecipeApiClient, RecipeApiClient>();
            builder.Services.AddSingleton<IRecipeDataRepository, RecipeDataRepository>();
            builder.Services.AddSingleton<ICategoryDataRepository, CategoryDataRepository>();
            builder.Services.AddSingleton<IIngredientDataRepository, IngredientDataRepository>();

            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<IngredientsPageViewModel>();
            builder.Services.AddSingleton<IngredientsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
