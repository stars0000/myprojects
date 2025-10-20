using Microsoft.Extensions.Logging;

namespace Quizapp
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
#endif

            // Register services
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<Questionpage1>();
            builder.Services.AddTransient<ResultsPage>();
            builder.Services.AddSingleton<viewmodels.MainViewModel>();
            builder.Services.AddSingleton<ViewModels.QuizViewModel>();

            return builder.Build();
        }
    }
}