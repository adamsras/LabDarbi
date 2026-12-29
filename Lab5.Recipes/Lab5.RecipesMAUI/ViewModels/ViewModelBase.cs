using System.Net;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Lab5.RecipesMAUI.ViewModels
{
    public class ViewModelBase : ObservableObject
    {
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string? _errorMessage;
        public string? ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        protected static string DescribeError(Exception ex)
        {
            return ex switch
            {
                HttpRequestException { StatusCode: HttpStatusCode.BadRequest } =>
                    "Serveris noraidīja datus (400). Pārbaudiet ievadītās vērtības.",
                HttpRequestException { StatusCode: HttpStatusCode.NotFound } =>
                    "Ieraksts nav atrasts (404). Iespējams, tas jau ir izdzēsts.",
                HttpRequestException { StatusCode: null } =>
                    "Nav savienojuma ar API. Pārbaudiet, vai Web API ir palaists.",
                HttpRequestException { StatusCode: >= HttpStatusCode.InternalServerError } =>
                    "Servera kļūda. Pārbaudiet, vai Web API var piekļūt datu bāzei.",
                TaskCanceledException =>
                    "API neatbild (beidzās gaidīšanas laiks).",
                _ => $"Kļūda: {ex.Message}"
            };
        }
    }
}
