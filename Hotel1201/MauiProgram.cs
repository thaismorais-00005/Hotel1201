using Microsoft.Extensions.Logging;

namespace Hotel1201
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
                    fonts.AddFont("kalam-Bold.ttf", "Kalam-Bold");
                    fonts.AddFont("kalam-Light.ttf", "Kalam-Light");
                    fonts.AddFont("kalam-Regular.ttf", "Kalam");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
