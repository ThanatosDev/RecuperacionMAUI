using Microsoft.Extensions.Logging;
using RecuperaciónMAUI.Services;
using RecuperaciónMAUI.ViewModels;

namespace RecuperaciónMAUI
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

#if DEBUG
    		builder.Logging.AddDebug();

            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddHttpClient<IUserService, DummyUserService>();

            builder.Services.AddSingleton<UserViewModel>();
#endif

            return builder.Build();
        }
    }
}
