// Это мы добавляем вверху, чтобы заработал ConfigureSyncfusionCore
using Syncfusion.Maui.Core.Hosting;

// Эти строки уже существуют по умолчанию
using Microsoft.Extensions.Logging;

namespace MyMauiCalendar // Убедись, что твое пространство имен совпадает
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()

                // 👇 ВОТ ГЛАВНОЕ ИЗМЕНЕНИЕ 👇
                // Добавляем эту строку для инициализации Syncfusion
                .ConfigureSyncfusionCore()
                // 👆 👆 👆

                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}