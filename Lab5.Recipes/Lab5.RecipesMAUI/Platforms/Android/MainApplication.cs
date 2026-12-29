using Android.App;
using Android.Runtime;

namespace Lab5.RecipesMAUI
{
    #if DEBUG
        [Application(UsesCleartextTraffic = true)]
    #else
        [Application]
    #endif
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
