namespace Lab5.RecipesData.Services
{
    public static class RecipeApiConstants
    {
        // Emulatorā 10.0.2.2 ir dators, kurā darbojas API
        public static readonly string BaseAddress =
            DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5214"
                : "http://localhost:5214";

        public const string RecipesUrl = "api/recipes";
        public const string IngredientsUrl = "ingredients";
        public const string CategoriesUrl = "api/categories";
    }
}
