using CommunityToolkit.Mvvm.Messaging.Messages;
using Lab5.RecipesData.Models;

namespace Lab5.RecipesMAUI.Messages
{
    public class RecipeUpdatedMessage : ValueChangedMessage<Recipe>
    {
        public RecipeUpdatedMessage(Recipe recipe) : base(recipe)
        {
        }
    }
}
