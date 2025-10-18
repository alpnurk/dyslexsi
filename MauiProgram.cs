using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Controls.Hosting;
using Syncfusion.Licensing;

namespace DyslexiaExamFormatter.Maui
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
                    fonts.AddFont("LexieReadable-Regular.ttf",    "LexieReadable");
                    fonts.AddFont("LexieReadable-Bold.ttf",       "LexieReadableBold");
                    fonts.AddFont("LexieReadable-Italic.ttf",     "LexieReadableItalic");
                    fonts.AddFont("LexieReadable-BoldItalic.ttf", "LexieReadableBoldItalic");
                });

            // (Varsa) Syncfusion lisansını ekle
            SyncfusionLicenseProvider.RegisterLicense("YOUR_SYNCFUSION_KEY");

            return builder.Build();
        }
    }
}
